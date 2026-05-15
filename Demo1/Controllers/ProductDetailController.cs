using System.Diagnostics;
using System.Threading.Tasks;
using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Controllers
{
    public class ProductDetailController : Controller
    {
        private readonly ILogger<ProductDetailController> _logger;
        private readonly AppDBContext _context;
        private AppDBContext? context;
        public ProductDetailController(ILogger<ProductDetailController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category) // nếu bạn muốn lấy luôn thông tin category
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            var randomProducts = await _context.Products
                .Where(p => p.Id != id)
                .OrderBy(p => Guid.NewGuid())
                .Take(3)
                .ToListAsync();

            ViewBag.RandomProducts = randomProducts;

            return View(product);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
