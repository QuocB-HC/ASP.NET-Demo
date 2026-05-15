using System.Diagnostics;
using System.Threading.Tasks;
using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Controllers
{
    public class ProductListController : Controller
    {
        private readonly ILogger<ProductListController> _logger;
        private readonly AppDBContext _context;
        private AppDBContext? context;
        public ProductListController(ILogger<ProductListController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index(int id)
        {
            // Lấy thông tin Category
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            var products = await _context.Products
                .Where(p => p.CategoryId == id)
                .ToListAsync();

            return View((category, products));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ActionResult Products()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult ProductsByName(string keyword)
        {
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                products = products.Where(p => p.Name.Contains(keyword));
            }

            return View("Products", products.ToList());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
