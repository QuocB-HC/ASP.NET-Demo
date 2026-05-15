namespace Demo1.Models
{
    public class CartItemModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int? Quantity { get; set; }
        public double? Price { get; set; }
        public double? Discount { get; set; }
        public double? TotalPrice {
            get { return Quantity * Price; }
        }
        public string Image {  get; set; }
        public CartItemModel() 
        {

        }
        public CartItemModel(Product product)
        {
            ProductId = product.Id;
            ProductName = product.Name;
            Quantity = 1;
            Price = product.Price;
            Discount = product.Discount;
            Image = product.Image;
        }
    }
}
