using FoodYP.Data;
using FoodYP.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodYP.Services
{

    public class OrderService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> CreateOrder(int cartId, string userId)
        {
            var cart = await _dbContext.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null)
            {
                return false;
            }

            cart.PaymentType = "Paid";
            cart.Status = "Completed";

            var order = new Order
            {
                UserId = userId,
                CartId = cartId,
                PaymentStatus = "Success",
                CreatedDate = DateTimeOffset.Now
            };

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
