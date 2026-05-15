using Demo1.AppData;
using Demo1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCategoryController : Controller
    {
        private readonly AppDBContext _context;

        public AdminCategoryController(AppDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.ToListAsync();

            return View(categories);
        }
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Categories.Add(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Category created successfully.";
                    return RedirectToAction("Categories");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error creating category: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please check the form.";
            }

            return View(model);
        }
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            return View(category);
        }
        [HttpPost]
        public async Task<IActionResult> EditCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Categories.Update(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Category updated successfully.";
                    return RedirectToAction("Categories");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error updating category: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid input. Please check the form.";
            }

            return View(model);
        }
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                try
                {
                    _context.Categories.Remove(category);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Category deleted successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error deleting category: " + ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Category not found.";
            }

            return RedirectToAction("Categories");
        }

    }
}
