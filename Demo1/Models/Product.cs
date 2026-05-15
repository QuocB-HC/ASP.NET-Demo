namespace Demo1.Models
{
    public class Product
    {
        public Product()
        {
            Date = DateTime.Now;
        }
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double? Price { get; set; }
        public bool? IsAvailability { get; set; }
        public int? Quanlity { get; set; }
        public string? Manufacturer { get; set; }
        public string? Image { get; set; }
        public double? Discount { get; set; }
        public DateTime? Date { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }
    }
}
