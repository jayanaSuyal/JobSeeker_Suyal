namespace FoodYP.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int CartId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
