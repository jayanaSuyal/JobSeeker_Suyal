using FoodYP.Data;
using FoodYP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodYP.Controllers.api
{
    [Authorize(Policy = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int cartId, string userId)
        {
            // Fetch the cart
            var cart = await _dbContext.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            // Update cart details
            cart.PaymentType = "Paid";
            cart.Status = "Completed";

            // Save order
            var order = new Order
            {
                UserId = userId,
                CartId = cartId,
                PaymentStatus = "Success",
                CreatedDate = DateTimeOffset.Now
            };

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Order created successfully", orderId = order.Id });
        }

        [HttpGet("{cartId}")]
        public async Task<IActionResult> GetOrderDetails(int cartId)
        {
            var cart = await _dbContext.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null)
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
