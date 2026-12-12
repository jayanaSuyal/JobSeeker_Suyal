using FoodY.Data;
using FoodY.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodY.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>The current active cart for a user, including product details.</summary>
        public async Task<Cart?> GetActiveCartAsync(string userId)
        {
            return await _dbContext.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .Where(c => c.UserId == userId && c.Status == "active")
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();
        }

        /// <summary>Loads a cart (optionally scoped to its owner) with product details.</summary>
        public async Task<Cart?> GetCartAsync(int cartId, string? userId = null)
        {
            var query = _dbContext.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(c => c.UserId == userId);
            }

            return await query.FirstOrDefaultAsync(c => c.Id == cartId);
        }

        /// <summary>
        /// Builds a fresh cart from the items the checkout page posted. Prices are always
        /// read from the Products table so the client cannot tamper with the total.
        /// </summary>
        public async Task<Cart> BuildCartAsync(string userId, IEnumerable<(int ProductId, int Quantity)> items)
        {
            var requested = items
                .Where(i => i.ProductId > 0 && i.Quantity > 0)
                .GroupBy(i => i.ProductId)
                .Select(g => (ProductId: g.Key, Quantity: g.Sum(x => x.Quantity)))
                .ToList();

            if (requested.Count == 0)
            {
                throw new InvalidOperationException("Your cart is empty.");
            }

            var productIds = requested.Select(i => i.ProductId).ToList();
            var products = await _dbContext.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // Any older active cart is superseded by the checkout snapshot.
            var staleCarts = await _dbContext.Carts
                .Where(c => c.UserId == userId && c.Status == "active")
                .ToListAsync();

            foreach (var stale in staleCarts)
            {
                stale.Status = "Abandoned";
            }

            var cart = new Cart
            {
                Name = Guid.NewGuid().ToString("N"),
                UserId = userId,
                Status = "active",
                PaymentType = "Not Paid",
                CreatedDate = DateTimeOffset.Now
            };

            foreach (var item in requested)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    continue;
                }

                cart.CartDetails.Add(new CartDetail
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = Math.Clamp(item.Quantity, 1, 99),
                    Price = product.Price,
                    UserId = userId,
                    CreatedDate = DateTimeOffset.Now
                });
            }

            if (cart.CartDetails.Count == 0)
            {
                throw new InvalidOperationException("None of the selected products are available.");
            }

            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();
            return cart;
        }

        /// <summary>Creates an order and closes the cart (used for Cash on Delivery).</summary>
        public async Task<Order> CreateOrderAsync(
            Cart cart,
            string userId,
            string paymentStatus,
            string paymentType,
            string customerName,
            string phone,
            string deliveryAddress,
            string? notes)
        {
            cart.PaymentType = paymentType;
            cart.Status = "Completed";

            return await AddOrderAsync(cart, userId, paymentStatus, paymentType,
                customerName, phone, deliveryAddress, notes);
        }

        /// <summary>
        /// Creates a pending order while Khalti payment is in flight. The cart stays
        /// active so the user can retry if the Khalti page is abandoned.
        /// </summary>
        public async Task<Order> CreatePendingOrderAsync(
            Cart cart,
            string userId,
            string paymentType,
            string customerName,
            string phone,
            string deliveryAddress,
            string? notes)
        {
            cart.PaymentType = paymentType;

            return await AddOrderAsync(cart, userId, "Pending", paymentType,
                customerName, phone, deliveryAddress, notes);
        }

        private async Task<Order> AddOrderAsync(
            Cart cart,
            string userId,
            string paymentStatus,
            string paymentType,
            string customerName,
            string phone,
            string deliveryAddress,
            string? notes)
        {
            var subtotal = cart.CartDetails.Sum(d => d.Price * d.Quantity);

            var order = new Order
            {
                UserId = userId,
                CartId = cart.Id,
                Cart = cart,
                PaymentStatus = paymentStatus,
                PaymentType = paymentType,
                Amount = Pricing.TotalFor(subtotal),
                CustomerName = customerName,
                Phone = phone,
                DeliveryAddress = deliveryAddress,
                Notes = notes,
                CreatedDate = DateTimeOffset.Now
            };

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }

        /// <summary>Loads an order with its cart and product lines, optionally scoped to its owner.</summary>
        public async Task<Order?> GetOrderAsync(int orderId, string? userId = null)
        {
            var query = _dbContext.Orders
                .Include(o => o.Cart)
                .ThenInclude(c => c!.CartDetails)
                .ThenInclude(cd => cd.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(o => o.UserId == userId);
            }

            return await query.FirstOrDefaultAsync(o => o.Id == orderId);
        }

        /// <summary>Marks a pending order as paid and completes its cart.</summary>
        public async Task<bool> MarkOrderPaidAsync(int orderId)
        {
            var order = await _dbContext.Orders
                .Include(o => o.Cart)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order is null)
            {
                return false;
            }

            order.PaymentStatus = "Paid";

            if (order.Cart is not null)
            {
                order.Cart.PaymentType = "Paid";
                order.Cart.Status = "Completed";
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>Total (including delivery) for a stored cart, in rupees.</summary>
        public async Task<decimal> GetCartTotalAsync(int cartId)
        {
            var cart = await _dbContext.Carts
                .Include(c => c.CartDetails)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart is null)
            {
                return 0m;
            }

            return Pricing.TotalFor(cart.CartDetails.Sum(d => d.Price * d.Quantity));
        }

        /// <summary>Backwards-compatible helper used by the API order controller.</summary>
        public async Task<bool> CreateOrder(int cartId, string userId)
        {
            var cart = await GetCartAsync(cartId, userId);
            if (cart is null)
            {
                return false;
            }

            await CreateOrderAsync(cart, userId, "Paid", "Khalti", string.Empty, string.Empty, string.Empty, null);
            return true;
        }
    }
}
