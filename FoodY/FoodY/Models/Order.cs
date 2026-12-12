namespace FoodY.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int CartId { get; set; }
        public Cart? Cart { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
        public string PaymentType { get; set; } = "Cash on Delivery";
        public decimal Amount { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;
    }
}
