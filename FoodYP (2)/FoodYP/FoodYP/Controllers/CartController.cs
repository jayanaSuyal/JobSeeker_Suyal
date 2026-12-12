using FoodYP.Data;
using FoodYP.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodYP.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public CartController(ApplicationDbContext context, UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<IdentityUser> signInManager
)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;

        }

        // Return a partial view for the Cart items
        public async Task<IActionResult> LoadCart()
        {
            // Get the currently signed-in user's ID
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(); // Or redirect to login
            }

            var cart = await _context.Carts
                                     .Include(c => c.CartDetails)
                                     .ThenInclude(cd => cd.Product)
                                     .FirstOrDefaultAsync(c => c.UserId == userId);
            if (cart == null)
            {
                return PartialView("_CartPartial", new Cart()); // Return an empty cart if none is found
            }

            return PartialView("_CartPartial", cart);
        }
    }
}

