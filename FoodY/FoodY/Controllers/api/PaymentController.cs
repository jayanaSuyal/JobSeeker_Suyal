using FoodY.Models;
using FoodY.Services;
using FoodY.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FoodY.Controllers.api
{
    /// <summary>
    /// Handles the two checkout payment paths:
    ///   POST api/payment/pay       -> Cash on Delivery or Khalti redirect
    ///   GET  api/payment/callback  -> Khalti return URL, verified server-side
    /// </summary>
    [EnableCors("AllowAllOrigins")]
    [Authorize(Policy = "User")]
    [Route("api/[controller]")]
    public class PaymentController : Controller
    {
        private readonly OrderService _orderService;
        private readonly KhaltiService _khaltiService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            OrderService orderService,
            KhaltiService khaltiService,
            UserManager<IdentityUser> userManager,
            ILogger<PaymentController> logger)
        {
            _orderService = orderService;
            _khaltiService = khaltiService;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost("pay")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay([FromForm] CheckoutViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m));

                TempData["CheckoutError"] = string.Join(" ", errors);
                return RedirectToAction("Checkout", "Home");
            }

            var postedItems = (model.Items ?? new List<CheckoutItem>())
                .Where(i => i.ProductId > 0 && i.Quantity > 0)
                .Select(i => (i.ProductId, i.Quantity))
                .ToList();

            Cart? cart;
            try
            {
                // Prefer the items posted by the page (the live cart), otherwise fall
                // back to the signed-in user's active cart in the database.
                cart = postedItems.Count > 0
                    ? await _orderService.BuildCartAsync(userId, postedItems)
                    : await _orderService.GetActiveCartAsync(userId);
            }
            catch (InvalidOperationException ex)
            {
                TempData["CheckoutError"] = ex.Message;
                return RedirectToAction("Checkout", "Home");
            }

            if (cart is null || cart.CartDetails.Count == 0)
            {
                TempData["CheckoutError"] = "Your cart is empty. Add a dish before checking out.";
                return RedirectToAction("Checkout", "Home");
            }

            var paymentMethod = (model.PaymentMethod ?? "cod").Trim().ToLowerInvariant();

            if (paymentMethod == "khalti")
            {
                return await StartKhaltiAsync(model, cart, userId);
            }

            var order = await _orderService.CreateOrderAsync(
                cart,
                userId,
                paymentStatus: "Pending",
                paymentType: "Cash on Delivery",
                model.FullName,
                model.Phone,
                model.Address,
                model.Notes);

            TempData["ClearCart"] = "1";
            return RedirectToAction("OrderConfirmation", "Home", new { id = order.Id });
        }

        private async Task<IActionResult> StartKhaltiAsync(CheckoutViewModel model, Cart cart, string userId)
        {
            // The order is created first (Pending) so it can be recovered from
            // Khalti's callback via purchase_order_id.
            var order = await _orderService.CreatePendingOrderAsync(
                cart,
                userId,
                paymentType: "Khalti",
                model.FullName,
                model.Phone,
                model.Address,
                model.Notes);

            var returnUrl = Url.Action("KhaltiCallback", "Payment", null, Request.Scheme)
                            ?? $"{Request.Scheme}://{Request.Host}/api/Payment/callback";

            var payload = new KhaltiPaymentRequest
            {
                return_url = returnUrl,
                website_url = $"{Request.Scheme}://{Request.Host}",
                amount = Pricing.ToPaisa(order.Amount),
                purchase_order_id = order.Id.ToString(),
                purchase_order_name = $"FoodY order #{order.Id}",
                customer_info = new CustomerInfo
                {
                    name = string.IsNullOrWhiteSpace(model.FullName) ? "FoodY Customer" : model.FullName,
                    email = User.Identity?.Name ?? "customer@foody.com.np",
                    phone = model.Phone ?? string.Empty
                }
            };

            try
            {
                var result = await _khaltiService.InitiateAsync(payload);
                return Redirect(result.payment_url!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to start Khalti payment for order {OrderId}", order.Id);
                TempData["CheckoutError"] = "We could not reach Khalti. Please try Cash on Delivery or try again.";
                return RedirectToAction("Checkout", "Home");
            }
        }

        [HttpGet("callback")]
        [AllowAnonymous]
        public async Task<IActionResult> KhaltiCallback(string? pidx, string? purchase_order_id, string? status)
        {
            if (string.IsNullOrWhiteSpace(pidx))
            {
                return BadRequest("Missing pidx.");
            }

            // Never trust the query string: verify the transaction with Khalti.
            var lookup = await _khaltiService.LookupAsync(pidx);
            if (lookup is null)
            {
                TempData["CheckoutError"] = "We could not verify the Khalti payment.";
                return RedirectToAction("Checkout", "Home");
            }

            if (!string.Equals(lookup.status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                TempData["CheckoutError"] = $"Khalti payment was not completed (status: {lookup.status ?? status ?? "unknown"}).";
                return RedirectToAction("Checkout", "Home");
            }

            // Prefer the order reference that Khalti itself returned; only fall
            // back to the query string when the lookup omits it.
            var orderIdText = !string.IsNullOrWhiteSpace(lookup.purchase_order_id)
                ? lookup.purchase_order_id
                : purchase_order_id;

            if (!int.TryParse(orderIdText, out var orderId))
            {
                return BadRequest("Invalid order reference.");
            }

            var order = await _orderService.GetOrderAsync(orderId);
            if (order is null)
            {
                return NotFound("Order not found.");
            }

            var expectedPaisa = Pricing.ToPaisa(order.Amount);
            if (lookup.total_amount > 0 && lookup.total_amount != expectedPaisa)
            {
                _logger.LogWarning(
                    "Khalti amount mismatch for order {OrderId}: expected {Expected}, got {Actual}",
                    orderId, expectedPaisa, lookup.total_amount);
                return BadRequest("Payment amount does not match the order total.");
            }

            await _orderService.MarkOrderPaidAsync(order.Id);
            TempData["ClearCart"] = "1";
            return RedirectToAction("OrderConfirmation", "Home", new { id = order.Id });
        }
    }
}
