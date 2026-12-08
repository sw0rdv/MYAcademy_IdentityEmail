using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmail.Context;
using MYAcademy_IdentityEmail.Entities;

namespace MYAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private static readonly string[] DefaultCategories = { "İş", "Kişisel", "Önemli", "Eğitim", "Finans", "Diğer" };

        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CategoryController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!await _context.Categories.AnyAsync(x => x.OwnerId == user.Id))
            {
                foreach (var name in DefaultCategories)
                {
                    _context.Categories.Add(new Category { CategoryName = name, OwnerId = user.Id });
                }
                await _context.SaveChangesAsync();
            }

            var categories = await _context.Categories
                .Where(x => x.OwnerId == user.Id)
                .OrderBy(x => x.CategoryName)
                .ToListAsync();

            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string? categoryName)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var name = categoryName?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                TempData["Error"] = "Etiket adı boş olamaz.";
                return RedirectToAction("Index");
            }

            if (await _context.Categories.AnyAsync(x => x.OwnerId == user.Id && x.CategoryName == name))
            {
                TempData["Error"] = $"\"{name}\" adında bir etiketiniz zaten var.";
                return RedirectToAction("Index");
            }

            _context.Categories.Add(new Category { CategoryName = name, OwnerId = user.Id });
            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{name}\" etiketi eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rename(int id, string? categoryName)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var category = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryID == id && x.OwnerId == user.Id);
            if (category == null) return NotFound();

            var name = categoryName?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                TempData["Error"] = "Etiket adı boş olamaz.";
                return RedirectToAction("Index");
            }

            if (await _context.Categories.AnyAsync(x => x.OwnerId == user.Id && x.CategoryID != id && x.CategoryName == name))
            {
                TempData["Error"] = $"\"{name}\" adında başka bir etiketiniz var.";
                return RedirectToAction("Index");
            }

            var oldName = category.CategoryName;
            category.CategoryName = name;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{oldName}\" etiketi \"{name}\" olarak değiştirildi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var category = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryID == id && x.OwnerId == user.Id);
            if (category == null) return NotFound();

            var asSender = await _context.Messages.Where(x => x.SenderCategoryId == id).ToListAsync();
            foreach (var m in asSender) m.SenderCategoryId = null;

            var asReceiver = await _context.Messages.Where(x => x.ReceiverCategoryId == id).ToListAsync();
            foreach (var m in asReceiver) m.ReceiverCategoryId = null;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"\"{category.CategoryName}\" etiketi silindi.";
            return RedirectToAction("Index");
        }
    }
}
