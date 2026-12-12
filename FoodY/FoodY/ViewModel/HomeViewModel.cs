namespace FoodY.ViewModel
{
    public class HomeViewModel
    {
        public List<FoodY.Models.Product> FeaturedProducts { get; set; } = new();
        public List<FoodY.Models.Category> Categories { get; set; } = new();
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
    }
}
