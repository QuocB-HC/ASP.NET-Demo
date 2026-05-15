using System.Diagnostics;
using Demo1.AppData;
using Demo1.Models;
using Demo1.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBContext _context;
        private AppDBContext? context;

        public HomeController(ILogger<HomeController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var latestProducts = _context.Products?
                .OrderByDescending(p => p.Date)
                .Take(6)
                .ToList() ?? new List<Product>();

            var discountedProducts = _context.Products?
                .Where(p => p.Discount > 0)
                .Take(6)
                .ToList() ?? new List<Product>();

            var model = new HomeViewModel
            {
                LatestProducts = latestProducts,
                DiscountedProducts = discountedProducts
            };

            ViewBag.Categories = _context.Categories.ToList();

            return View(model);
        }
        public IActionResult Privacy()
        {
            return View();

        }
        public ActionResult About()
        {
            return View("~/Views/About/Index.cshtml");
        }
        public ActionResult Contact()
        {
            return View("~/Views/Contact/Index.cshtml");
        }
        public ActionResult FAQs()
        {
            return View("~/Views/FAQs/Index.cshtml");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
