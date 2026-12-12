using FoodY.Data;
using FoodY.Helpers;
using FoodY.Models;
using FoodY.Services;
using FoodY.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FoodY.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly OrderService _orderService;

        public HomeController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            OrderService orderService)
        {
            _context = context;
            _userManager = userManager;
            _orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                FeaturedProducts = await _context.Products
                    .Include(p => p.Category)
                    .OrderBy(p => p.Id)
                    .Take(8)
                    .ToListAsync(),
                Categories = await _context.Categories
                    .Include(c => c.Products)
                    .OrderBy(c => c.Name)
                    .ToListAsync(),
                ProductCount = await _context.Products.CountAsync(),
                CategoryCount = await _context.Categories.CountAsync()
            };

            return View(vm);
        }

        /// <summary>
        /// Displays the checkout page for the signed-in user. The page prefers the
        /// live (localStorage) cart for display and posts it back on submit; if the
        /// user has a server-side cart it is rendered as a fallback.
        /// </summary>
        [Authorize(Policy = "User")]
        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var user = await _userManager.GetUserAsync(User);

            var vm = new CheckoutViewModel
            {
                FullName = user?.Email?.Split('@')[0] ?? string.Empty,
                Email = user?.Email,
                Phone = user?.PhoneNumber ?? string.Empty
            };

            var cart = await _orderService.GetActiveCartAsync(userId);
            if (cart is not null)
            {
                vm.Items = cart.CartDetails
                    .Where(d => d.Product is not null)
                    .Select(d => new CheckoutItem
                    {
                        ProductId = d.ProductId,
                        Quantity = d.Quantity,
                        Name = d.Product!.Name,
                        Price = d.Price > 0 ? d.Price : d.Product.Price,
                        Emoji = FoodArt.EmojiFor(d.Product.Name),
                        Art = FoodArt.ArtClassFor(d.Product.Name)
                    })
                    .ToList();

                vm.Subtotal = vm.Items.Sum(i => i.Price * i.Quantity);
                vm.DeliveryFee = Pricing.DeliveryFor(vm.Subtotal);
                vm.Total = vm.Subtotal + vm.DeliveryFee;
            }

            if (TempData["CheckoutError"] is string error)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(vm);
        }

        /// <summary>Shows the receipt for an order that belongs to the signed-in user.</summary>
        [Authorize(Policy = "User")]
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var order = await _orderService.GetOrderAsync(id, userId);
            if (order is null)
            {
                return NotFound();
            }

            // Set by the payment actions after a successful/placed order.
            ViewData["ClearCart"] = string.Equals(
                TempData["ClearCart"]?.ToString(), "1", StringComparison.Ordinal);

            return View(order);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
