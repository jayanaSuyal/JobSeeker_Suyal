using FoodYP.Data;
using FoodYP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodYP.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        private const string CartIdCookieName = "CartId";
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<CartController1> _logger; // Add logger


        public CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<IdentityUser> signInManager,
           ILogger<CartController1> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _logger = logger;
        }
        [HttpPost("AddItemInCart")]
        public async Task<IActionResult> AddItemInCart([FromBody] CartItemRequest request)
        {
            if (request == null || request.Quantity <= 0 || request.ProductId <= 0)
            {
                return BadRequest("Invalid request parameters.");
            }

            try
            {
                // Determine the cart ID based on user status
                string cartId;

                if (string.IsNullOrEmpty(request.UserId) || request.UserId == "guest")
                {
                    // For guest users, use the cart ID from cookie
                    cartId = GetOrCreateCartId();
                }
                else
                {
                    // For logged-in users, find their active cart or create a new one
                    var existingCart = await _context.Carts
                        .FirstOrDefaultAsync(c => c.UserId == request.UserId && c.Status == "active");

                    if (existingCart != null)
                    {
                        cartId = existingCart.Name;
                    }
                    else
                    {
                        // No active cart for this user, create a new cart ID
                        cartId = Guid.NewGuid().ToString();
                    }
                }

                // Check if the product exists
                var product = await _context.Products.FindAsync(request.ProductId);
                if (product == null)
                {
                    return NotFound("Product not found");
                }

                // Find or create cart
                var cart = await _context.Carts
                    .Include(c => c.CartDetails)
                    .FirstOrDefaultAsync(c => c.Name == cartId && c.Status == "active");

                // If the cart doesn't exist, create a new one
                if (cart == null)
                {
                    cart = new Cart
                    {
                        Name = cartId,
                        UserId = request.UserId == "guest" ? null : request.UserId,
                        Status = "active",
                        CreatedDate = DateTimeOffset.Now,
                        CartDetails = new List<CartDetail>()
                    };
                    _context.Carts.Add(cart);
                }

                // Check if the product is already in the cart
                var cartDetail = cart.CartDetails.FirstOrDefault(cd => cd.ProductId == request.ProductId);
                if (cartDetail != null)
                {
                    // Update quantity if the product is already in the cart
                    cartDetail.Quantity += request.Quantity;
                    // Ensure user ID is assigned when known
                    if (!string.IsNullOrEmpty(request.UserId) && request.UserId != "guest")
                    {
                        cartDetail.UserId = request.UserId;
                    }
                }
                else
                {
                    // Add a new CartDetail for the product
                    var newCartDetail = new CartDetail
                    {
                        Cart = cart,
                        ProductId = request.ProductId,
                        Quantity = request.Quantity,
                        Price = product.Price,
                        CreatedDate = DateTimeOffset.Now,
                        UserId = request.UserId == "guest" ? null : request.UserId
                    };

                    cart.CartDetails.Add(newCartDetail);
                }

                // If user is now logged in but cart was created as guest, update the cart's user ID
                if (!string.IsNullOrEmpty(request.UserId) && request.UserId != "guest" && string.IsNullOrEmpty(cart.UserId))
                {
                    cart.UserId = request.UserId;
                }

                // Save all changes to the database
                await _context.SaveChangesAsync();

                // Return success response with the cart data
                return Ok(new
                {
                    Success = true,
                    Message = "Product added successfully",
                    Cart = new
                    {
                        Id = cart.Id,
                        ItemCount = cart.CartDetails.Sum(d => d.Quantity),
                        Total = cart.CartDetails.Sum(d => d.Quantity * d.Price)
                    }
                });
            }
            catch (Exception ex)
            {
                // Log exception with detailed information
                _logger.LogError(ex, "Error adding item to cart for UserId: {UserId}, ProductId: {ProductId}",
                    request.UserId, request.ProductId);
                return StatusCode(500, "Internal server error while saving changes. Please try again later.");
            }
        }

        // 1. CartController.cs - Add a method to migrate cart
        // Add this method to your CartController.cs

        [HttpPost("MigrateGuestCart")]
        public async Task<IActionResult> MigrateGuestCart(string guestCartId, string userId)
        {
            if (string.IsNullOrEmpty(guestCartId) || string.IsNullOrEmpty(userId))
            {
                return BadRequest("Invalid cart ID or user ID");
            }

            // Get the guest cart
            var guestCart = await _context.Carts
                .Include(c => c.CartDetails)
                .ThenInclude(cd => cd.Product)
                .FirstOrDefaultAsync(c => c.Name == guestCartId && c.Status == "active");

            if (guestCart == null || !guestCart.CartDetails.Any())
            {
                return Ok(new { message = "No items to migrate" });
            }

            // Get or create user cart
            var userCart = await _context.Carts
                .Include(c => c.CartDetails)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Status == "active");

            if (userCart == null)
            {
                userCart = new Cart
                {
                    Name = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Status = "active",
                    CreatedDate = DateTimeOffset.Now,
                    CartDetails = new List<CartDetail>()
                };
                _context.Carts.Add(userCart);
            }

            // Migrate items from guest cart to user cart
            foreach (var item in guestCart.CartDetails)
            {
                // Check if product already exists in user cart
                var existingItem = userCart.CartDetails
                    .FirstOrDefault(cd => cd.ProductId == item.ProductId);

                if (existingItem != null)
                {
                    // Update quantity if product already exists
                    existingItem.Quantity += item.Quantity;
                }
                else
                {
                    // Add new item to user cart
                    var newCartDetail = new CartDetail
                    {
                        Cart = userCart,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        CreatedDate = DateTimeOffset.Now,
                        UserId = userId
                    };
                    userCart.CartDetails.Add(newCartDetail);
                }
            }

            // Mark the guest cart as inactive
            guestCart.Status = "migrated";

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Cart migrated successfully" });
        }

        // 2. Modify GetCart method to handle both cases consistently
        [HttpGet("GetCart")]
        public async Task<IActionResult> GetCart(string userId)
        {
            var cartId = GetOrCreateCartId();

            // If userId is provided and not "guest", get cart by userId
            // Otherwise, use the cartId from cookie
            var cartQuery = _context.Carts.AsQueryable();

            if (!string.IsNullOrEmpty(userId) && userId != "guest")
            {
                cartQuery = cartQuery.Where(c => c.UserId == userId && c.Status == "active");
            }
            else
            {
                cartQuery = cartQuery.Where(c => c.Name == cartId && c.Status == "active");
            }

            var cart = await cartQuery
                .Select(c => new
                {
                    cartDetails = c.CartDetails.Select(ci => new
                    {
                        id = ci.Id,
                        product = new
                        {
                            name = ci.Product.Name
                        },
                        price = ci.Product.Price,
                        quantity = ci.Quantity
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (cart == null)
            {
                return Ok(new { cartDetails = new List<object>() });
            }

            return Ok(cart);
        }
        private string GetOrCreateCartId()
        {
            if (!Request.Cookies.TryGetValue(CartIdCookieName, out string cartId))
            {
                cartId = Guid.NewGuid().ToString();
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                Response.Cookies.Append(CartIdCookieName, cartId, cookieOptions);
            }
            return cartId;
        }
        // Remove GetCart1 method as it's no longer needed

        [HttpPut("updateQuantity/{cartDetailId}")]
        public async Task<IActionResult> UpdateQuantity(int cartDetailId, [FromBody] int quantity)
        {
            if (quantity <= 0)
            {
                return BadRequest("Quantity must be greater than zero");
            }

            var cartDetail = await _context.CartDetails.FindAsync(cartDetailId);
            if (cartDetail == null)
            {
                return NotFound("Cart item not found");
            }

            // Update the quantity
            cartDetail.Quantity = quantity;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Quantity updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating quantity for cart detail ID: {CartDetailId}", cartDetailId);
                return StatusCode(500, "An error occurred while updating the quantity");
            }
        }



    }
}
