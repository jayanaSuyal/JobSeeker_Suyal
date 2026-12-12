using FoodY.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FoodY.Controllers.api
{
    [Authorize(Policy = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly UserManager<IdentityUser> _userManager;

        public OrderController(OrderService orderService, UserManager<IdentityUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        /// <summary>Completes the signed-in user's cart as a paid Khalti order.</summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder(int cartId)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var cart = await _orderService.GetCartAsync(cartId, userId);
            if (cart is null)
            {
                return NotFound("Cart not found.");
            }

            var order = await _orderService.CreateOrderAsync(
                cart, userId, "Paid", "Khalti", string.Empty, string.Empty, string.Empty, null);

            return Ok(new { message = "Order created successfully", orderId = order.Id });
        }

        [HttpGet("{cartId}")]
        public async Task<IActionResult> GetOrderDetails(int cartId)
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _orderService.GetCartAsync(cartId, userId);
            if (cart is null)
            {
                return NotFound("Cart not found.");
            }

            var orderDetails = new
            {
                CartId = cart.Id,
                UserId = cart.UserId,
                CreatedDate = cart.CreatedDate,
                PaymentType = cart.PaymentType,
                Status = cart.Status,
                Items = cart.CartDetails.Select(cd => new
                {
                    ProductName = cd.Product.Name,
                    Quantity = cd.Quantity,
                    Price = cd.Price
                }),
                TotalAmount = cart.CartDetails.Sum(cd => cd.Quantity * cd.Price)
            };

            return Ok(orderDetails);
        }
    }
}
