namespace Demo1.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> LatestProducts { get; set; } = new();
        public List<Product> DiscountedProducts { get; set; } = new();
    }
}
