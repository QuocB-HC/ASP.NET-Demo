using System.ComponentModel.DataAnnotations;

namespace Demo1.Models
{
    public class Order
    {
        public Order()
        {
            CreatedAt = DateTime.Now;
        }
        public int? Id { get; set; }
        [StringLength(450)]// chiều dài bằng userid trong bảng user dùng cho identity
        public string UserId { get; set; } = null!;
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public double? TotalPrice { get; set; }
        public string? Address { get; set; }

        public ICollection<OrderProduct>? OrderProducts { get; set; }
    }
}
