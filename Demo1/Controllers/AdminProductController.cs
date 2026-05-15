using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductController : Controller
    {
        private readonly AppDBContext _context;

        public AdminProductController(AppDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return View(products);
        }
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Products.Add(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Product created successfully.";
                    return RedirectToAction("Products");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error creating product: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please check the form.";
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(model);
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> EditProduct(Product model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == model.Id);
                    if (existing != null)
                    {
                        model.Date = existing.Date;
                    }

                    _context.Products.Update(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Product updated successfully.";
                    return RedirectToAction("Products");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error updating product: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please check the form.";
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(model);
        }
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                try
                {
                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Product deleted successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error deleting product: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Product not found.";
            }

            return RedirectToAction("Products");
        }

    }
}
