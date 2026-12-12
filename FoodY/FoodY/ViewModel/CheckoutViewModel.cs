using System.ComponentModel.DataAnnotations;

namespace FoodY.ViewModel
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(200)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a phone number.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(50)]
        [Display(Name = "Phone number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a delivery address.")]
        [StringLength(500)]
        [Display(Name = "Delivery address")]
        public string Address { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Order notes (optional)")]
        public string? Notes { get; set; }

        /// <summary>cod or khalti</summary>
        [Required]
        public string PaymentMethod { get; set; } = "cod";

        public string? Email { get; set; }

        /// <summary>
        /// Items posted by the checkout page. Only ProductId and Quantity are trusted;
        /// the server always looks prices up again before charging anything.
        /// </summary>
        public List<CheckoutItem> Items { get; set; } = new();

        // Display-only values, filled by the Checkout action.
        public decimal Subtotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Total { get; set; }
    }

    public class CheckoutItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;

        // Display-only values; never trusted on post-back.
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Emoji { get; set; } = "🍽️";
        public string Art { get; set; } = "art-1";
        public decimal LineTotal => Price * Quantity;
    }
}
