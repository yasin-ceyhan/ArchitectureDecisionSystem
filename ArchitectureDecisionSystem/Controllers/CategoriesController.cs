
using ArchitectureDecisionSystem.Data;
using ArchitectureDecisionSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDecisionSystem.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kategorileri listele
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderByDescending(c => c.UpdatedAt)
                .ThenByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(categories);
        }

        // Yeni kategori formu
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Yeni kategori kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Kategori bilgileri geçersiz. Lütfen alanları kontrol edin.";
                return View(model);
            }

            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = model.CreatedAt;

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Kategori başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        // Kategori düzenleme formu
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // Kategori güncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Kategori bilgileri geçersiz. Lütfen alanları kontrol edin.";
                return View(model);
            }

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            category.Name = model.Name;
            category.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Kategori başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Kategori silme onay sayfası
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // Kategori sil
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.ArchitectureDecisions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                TempData["Error"] = "Silinmek istenen kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (category.ArchitectureDecisions.Any())
            {
                TempData["Error"] =
                    "Bu kategoriye bağlı kararlar bulunduğu için kategori silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Kategori başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
