using System.Security.Claims;
using Demo1.AppData;
using Demo1.Models;
using Demo1.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDBContext _context;

        public OrderController(AppDBContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(string Address)
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");

            if (cartItems == null || !cartItems.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index", "Cart");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = new Order
            {
                UserId = userId,
                Status = "Success",
                Address = Address,
                CreatedAt = DateTime.Now,
                TotalPrice = cartItems.Sum(x => x.Price * x.Quantity),
                OrderProducts = new List<OrderProduct>()
            };

            foreach (var item in cartItems)
            {
                order.OrderProducts.Add(new OrderProduct
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });

                // Giảm số lượng tồn kho của sản phẩm
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    if (product.Quanlity >= item.Quantity)
                    {
                        product.Quanlity -= item.Quantity;
                        _context.Products.Update(product);
                    }
                    else
                    {
                        TempData["Error"] = $"Sản phẩm {product.Name} không đủ số lượng trong kho.";
                        return RedirectToAction("Index", "Cart");
                    }
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); // Lưu Order, OrderProducts và cập nhật Product.Quantity

            HttpContext.Session.Remove("Cart"); // Xoá giỏ hàng sau khi đặt hàng

            return RedirectToAction("Success");
        }


        public IActionResult Success()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
