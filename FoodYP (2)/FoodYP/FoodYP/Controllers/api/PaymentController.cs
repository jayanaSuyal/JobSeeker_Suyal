using FoodYP.Models;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FoodYP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using FoodYP.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using Azure.Core;

namespace FoodYP.Controllers.api
{
    [EnableCors("AllowAllOrigins")]
    [Authorize(Policy = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        private readonly OrderService _orderService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<CartController1> _logger;

        public PaymentController(HttpClient httpClient, OrderService orderService,ApplicationDbContext context, UserManager<IdentityUser> userManager,
   RoleManager<IdentityRole> roleManager,
   SignInManager<IdentityUser> signInManager,
      ILogger<CartController1> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _logger = logger;
            _httpClient = httpClient;
            _orderService = orderService;
        }

    
        [HttpPost("khalti")]
        public async Task<IActionResult> InitiateKhaltiPayment([FromBody] KhaltiPaymentRequest payload)
        {
            try

            {
                if (payload == null)
                    return BadRequest("Invalid payload.");
                // Convert payload to JSON
                var jsonPayload = JsonConvert.SerializeObject(payload, Formatting.Indented);
                Console.WriteLine($"Payload to Khalti:\n{jsonPayload}");

                // Create a request message to the Khalti API
                var url = "https://a.khalti.com/api/v2/epayment/initiate/";
                var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json")
                };
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Key", "2d05425c833a450b98dc6c3a72a16a0b");

                // Send request to Khalti API
                var response = await _httpClient.SendAsync(requestMessage);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var khaltiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    var paymentUrl = (string)khaltiResponse.payment_url;

                    if (!string.IsNullOrEmpty(paymentUrl))
                    {
                        // Use OrderService to create the order
                       // var cartId = int.Parse(payload.purchase_order_id);
                        var userId = _userManager.GetUserId(User);
                        

                        var cartId = await _context.Carts
                        .FirstOrDefaultAsync(c => c.UserId == userId && c.Status == "active");
                        // var userId = payload.customer_info.email;

                        if (cartId != null)
                        {
                            var isOrderCreated = await _orderService.CreateOrder(cartId.Id, userId);
                        }
                        else
                        {
                            // Handle case where no active cart was found
                            throw new Exception("No active cart found for the user.");
                            // Or return an error response depending on your context
                        }

                     
                        return Ok(new { paymentUrl });
                    }
                    else
                    {
                        return BadRequest("Payment URL not provided in the Khalti response.");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error from Khalti API: {errorContent}");

                    // Return the specific error from Khalti
                    return StatusCode((int)response.StatusCode, errorContent);
                }
            }
            catch (JsonException ex)
            {
                // Handle JSON parsing errors
                Console.WriteLine($"JSON Parsing Error: {ex.Message}");
                return BadRequest("Invalid payload format.");
            }
            catch (Exception ex)
            {
                // General error handler
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while processing the request.");
            }
        }





    }
}
