using Demo1.AppData;
using Demo1.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.ViewComponents
{
    public class CategoryListViewComponent : ViewComponent
    {
        private readonly ILogger<CategoryListViewComponent> _logger;
        private readonly AppDBContext _context;
        private AppDBContext? context;
        public CategoryListViewComponent(ILogger<CategoryListViewComponent> logger, AppDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }
    }
}
