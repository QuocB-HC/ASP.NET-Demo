using System.Diagnostics;
using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.Controllers
{
    public class CategoryListController : Controller
    {
        private readonly ILogger<CategoryListController> _logger;
        private readonly AppDBContext _context;
        private AppDBContext? context;
        public CategoryListController(ILogger<CategoryListController> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index()
        {
            List<Category> categoryList = this._context.Categories.ToList();

            return View(categoryList);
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
