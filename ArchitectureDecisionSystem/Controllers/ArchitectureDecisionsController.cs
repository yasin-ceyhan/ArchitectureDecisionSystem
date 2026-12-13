
using ArchitectureDecisionSystem.Data;
using ArchitectureDecisionSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ArchitectureDecisionSystem.Services;

namespace ArchitectureDecisionSystem.Controllers
{
    public class ArchitectureDecisionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DecisionPdfService _pdfService;

        public ArchitectureDecisionsController(ApplicationDbContext context, DecisionPdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        // Kararları listele
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var decisions = await _context.ArchitectureDecisions
                .Include(d => d.Category)
                .Include(d => d.SelectedDecision)
                .OrderByDescending(d => d.UpdatedAt > d.CreatedAt
                    ? d.UpdatedAt
                    : d.CreatedAt)
                .ToListAsync();

            return View(decisions);
        }

        // Yeni karar sayfası
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View(new ArchitectureDecision());
        }



        // Yeni karar kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArchitectureDecision model)
        {
            if (model.SelectedDecision == null ||
                string.IsNullOrWhiteSpace(model.SelectedDecision.Name))
            {
                ModelState.AddModelError(
                    "SelectedDecision.Name",
                    "Alınan karar zorunludur.");
            }

            var postedOptions = model.Options?.ToList()
                ?? new List<DecisionOption>();

            for (int i = 0; i < postedOptions.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(postedOptions[i].Name))
                {
                    ModelState.AddModelError(
                        $"Options[{i}].Name",
                        "Alternatif adı zorunludur.");
                }
            }

            // Kategorinin gerçekten mevcut olduğunu kontrol et
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == model.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryId),
                    "Geçerli bir kategori seçilmelidir.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Karar kaydedilemedi. Lütfen hatalı alanları kontrol edin.";

                await LoadCategories();
                return View(model);
            }

            var alternatives = postedOptions
                .Where(o => !string.IsNullOrWhiteSpace(o.Name))
                .ToList();

            try
            {
                var now = DateTime.Now;

                var decision = new ArchitectureDecision
                {
                    Title = model.Title,
                    CategoryId = model.CategoryId,
                    Category = category!,
                    ProblemAndNeed = model.ProblemAndNeed,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _context.ArchitectureDecisions.Add(decision);
                await _context.SaveChangesAsync();

                // Seçilen karar
                var selectedDescription =
                    model.SelectedDecision!.CurrentDescription?.Trim();

                var selectedDecision = new DecisionOption
                {
                    ArchitectureDecisionId = decision.Id,
                    ArchitectureDecision = decision,
                    Name = model.SelectedDecision.Name.Trim(),
                    InitialDescription = selectedDescription,
                    CurrentDescription = selectedDescription
                };

                _context.DecisionOptions.Add(selectedDecision);
                await _context.SaveChangesAsync();

                decision.SelectedDecisionId = selectedDecision.Id;

                // Alternatifler
                foreach (var option in alternatives)
                {
                    var description = option.CurrentDescription?.Trim();

                    option.Id = 0;
                    option.ArchitectureDecisionId = decision.Id;
                    option.ArchitectureDecision = decision;
                    option.InitialDescription = description;
                    option.CurrentDescription = description;
                }

                if (alternatives.Any())
                {
                    _context.DecisionOptions.AddRange(alternatives);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Mimari karar başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Mimari karar eklenirken bir hata oluştu.";

                await LoadCategories();
                return View(model);
            }
        }



        // Karar düzenleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Geçersiz karar numarası.";
                return RedirectToAction(nameof(Index));
            }

            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Options)
                .Include(d => d.SelectedDecision)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Düzenlenecek karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategories();
            return View(decision);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ArchitectureDecision model)
        {
            if (id != model.Id)
                return NotFound();

            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Options)
                .Include(d => d.SelectedDecision)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Güncellenecek karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var postedOptions = model.Options?.ToList()
                ?? new List<DecisionOption>();

            // Alternatif adlarını kontrol et
            for (int i = 0; i < postedOptions.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(postedOptions[i].Name))
                {
                    ModelState.AddModelError(
                        $"Options[{i}].Name",
                        "Alternatif adı zorunludur.");
                }
            }

            var existingIds = postedOptions
                .Where(o => o.Id > 0)
                .Select(o => o.Id)
                .ToList();

            if (existingIds.Distinct().Count() != existingIds.Count ||
                existingIds.Any(optionId =>
                    !decision.Options.Any(o =>
                        o.Id == optionId &&
                        o.Id != decision.SelectedDecisionId)))
            {
                ModelState.AddModelError(
                    "Options",
                    "Geçersiz alternatif bilgisi.");
            }

            if (model.SelectedDecision == null ||
                string.IsNullOrWhiteSpace(model.SelectedDecision.Name))
            {
                ModelState.AddModelError(
                    "SelectedDecision.Name",
                    "Alınan karar alanı zorunludur.");
            }
            else if (decision.SelectedDecision == null ||
                     model.SelectedDecision.Id != decision.SelectedDecision.Id)
            {
                ModelState.AddModelError(
                    "SelectedDecision",
                    "Alınan karar bilgisi geçersiz.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Karar güncellenemedi. Lütfen hatalı alanları kontrol edin.";

                await LoadCategories();
                return View(model);
            }

            try
            {
                decision.Title = model.Title;
                decision.CategoryId = model.CategoryId;
                decision.ProblemAndNeed = model.ProblemAndNeed;
                decision.UpdatedAt = DateTime.Now;

                // Seçilen kararın bilgileri
                decision.SelectedDecision!.Name =
                    model.SelectedDecision!.Name.Trim();

                decision.SelectedDecision.InitialDescription =
                    model.SelectedDecision.InitialDescription;

                decision.SelectedDecision.CurrentDescription =
                    model.SelectedDecision.CurrentDescription;

                // Mevcut alternatifleri güncelle
                foreach (var postedOption in postedOptions.Where(o => o.Id > 0))
                {
                    var existingOption = decision.Options
                        .FirstOrDefault(o => o.Id == postedOption.Id);

                    if (existingOption == null)
                        continue;

                    existingOption.Name = postedOption.Name.Trim();
                    existingOption.InitialDescription =
                        postedOption.InitialDescription;

                    existingOption.CurrentDescription =
                        postedOption.CurrentDescription;
                }

                // Silinmek istenen alternatifler
                var optionsToDelete = decision.Options
                    .Where(o =>
                        o.Id != decision.SelectedDecisionId &&
                        !existingIds.Contains(o.Id))
                    .ToList();

                // Geçmişte kullanılan seçenekleri silme
                var historyRecords = await _context.DecisionHistory
                    .Where(h => h.ArchitectureDecisionId == decision.Id)
                    .Select(h => new
                    {
                        h.PreviousDecisionOptionId,
                        h.NewDecisionOptionId
                    })
                    .ToListAsync();

                var protectedIds = historyRecords
                    .SelectMany(h => new int?[]
                    {
                        h.PreviousDecisionOptionId,
                        h.NewDecisionOptionId
                    })
                    .Where(optionId => optionId.HasValue)
                    .Select(optionId => optionId!.Value)
                    .ToHashSet();

                var safeToDelete = optionsToDelete
                    .Where(o => !protectedIds.Contains(o.Id))
                    .ToList();

                var protectedOptions = optionsToDelete
                    .Where(o => protectedIds.Contains(o.Id))
                    .ToList();

                _context.DecisionOptions.RemoveRange(safeToDelete);

                // Yeni alternatifleri ekle
                var newOptions = postedOptions
                    .Where(o =>
                        o.Id <= 0 &&
                        !string.IsNullOrWhiteSpace(o.Name))
                    .Select(o => new DecisionOption
                    {
                        ArchitectureDecisionId = decision.Id,
                        Name = o.Name.Trim(),
                        InitialDescription = o.InitialDescription,
                        CurrentDescription = o.CurrentDescription
                    })
                    .ToList();

                if (newOptions.Any())
                    _context.DecisionOptions.AddRange(newOptions);

                await _context.SaveChangesAsync();
                if (protectedOptions.Any())
                {
                    TempData["Warning"] =
                        "Güncelleme tamamlandı ancak bazı alternatifler karar geçmişinde kullanıldıkları için silinemedi.";
                }
                else
                {
                    TempData["Success"] = "Mimari karar başarıyla güncellendi.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Mimari karar güncellenirken bir hata oluştu.";

                await LoadCategories();
                return View(model);
            }
        }




        // Karar silme işlemi

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Options)
                .Include(d => d.DecisionHistories)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Silinecek karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Önce karar geçmişini sil
                _context.DecisionHistory.RemoveRange(decision.DecisionHistories);

                // Seçili karar ilişkisini kaldır
                decision.SelectedDecisionId = null;
                await _context.SaveChangesAsync();

                // Karara bağlı seçenekleri sil
                _context.DecisionOptions.RemoveRange(decision.Options);
                await _context.SaveChangesAsync();

                // Son olarak mimari kararı sil
                _context.ArchitectureDecisions.Remove(decision);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Mimari karar başarıyla silindi.";
            }
            catch
            {
                TempData["Error"] = "Mimari karar silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }


        // Karar ayrıntıları
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Geçersiz karar numarası.";
                return RedirectToAction(nameof(Index));
            }

            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Category)
                .Include(d => d.Options)
                .Include(d => d.SelectedDecision)
                .Include(d => d.DecisionHistories)
                    .ThenInclude(h => h.PreviousDecisionOption)
                .Include(d => d.DecisionHistories)
                    .ThenInclude(h => h.NewDecisionOption)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(decision);
        }


        [HttpGet]
        public async Task<IActionResult> ExportPdf(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Geçersiz karar numarası.";
                return RedirectToAction(nameof(Index));
            }

            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Category)
                .Include(d => d.Options)
                .Include(d => d.SelectedDecision)
                .Include(d => d.DecisionHistories)
                    .ThenInclude(h => h.PreviousDecisionOption)
                .Include(d => d.DecisionHistories)
                    .ThenInclude(h => h.NewDecisionOption)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "PDF oluşturulacak karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                byte[] pdfBytes = _pdfService.GeneratePdf(decision);

                string safeTitle = decision.Title;

                string[,] replacements =
                {
                    { "ç", "c" }, { "Ç", "C" },
                    { "ğ", "g" }, { "Ğ", "G" },
                    { "ı", "i" }, { "İ", "I" },
                    { "ö", "o" }, { "Ö", "O" },
                    { "ş", "s" }, { "Ş", "S" },
                    { "ü", "u" }, { "Ü", "U" }
                };

                for (int i = 0; i < replacements.GetLength(0); i++)
                {
                    safeTitle = safeTitle.Replace(
                        replacements[i, 0],
                        replacements[i, 1]);
                }

                safeTitle = System.Text.RegularExpressions.Regex.Replace(
                    safeTitle,
                    @"[^a-zA-Z0-9]+",
                    "_").Trim('_');

                string fileName =
                    $"MimariKarar_{safeTitle}_{DateTime.Now:dd_MM_yyyy_HH_mm}.pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch
            {
                TempData["Error"] = "PDF oluşturulurken bir hata meydana geldi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }


        // Kategorileri yükle
        private async Task LoadCategories()
        {
            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        // Karar değişikliği sayfası
        [HttpGet]
        public async Task<IActionResult> ChangeDecision(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Geçersiz karar numarası.";
                return RedirectToAction(nameof(Index));
            }

            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Category)
                .Include(d => d.SelectedDecision)
                .Include(d => d.Options)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Alternatives = decision.Options
                .Where(o => o.Id != decision.SelectedDecisionId)
                .ToList();

            return View(decision);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDecision(
            int id,
            string decisionType,
            int? selectedDecisionId,
            string? newDecisionName,
            string? previousDecisionDescription,
            string? newDecisionDescription)
        {
            var decision = await _context.ArchitectureDecisions
                .Include(d => d.Options)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decision == null)
            {
                TempData["Error"] = "Karar bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var previousDecision = decision.Options
                .FirstOrDefault(o => o.Id == decision.SelectedDecisionId);

            if (previousDecision == null)
            {
                TempData["Error"] = "Mevcut alınan karar bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            DecisionOption? newDecision = null;

            if (decisionType == "existing")
            {
                if (selectedDecisionId == null)
                {
                    TempData["Error"] = "Lütfen yeni bir karar seçiniz.";
                    return RedirectToAction(nameof(ChangeDecision), new { id });
                }

                newDecision = decision.Options
                    .FirstOrDefault(o => o.Id == selectedDecisionId);

                if (newDecision == null || newDecision.Id == previousDecision.Id)
                {
                    TempData["Error"] = "Geçersiz karar seçimi.";
                    return RedirectToAction(nameof(ChangeDecision), new { id });
                }
            }
            else if (decisionType == "new")
            {
                if (string.IsNullOrWhiteSpace(newDecisionName))
                {
                    TempData["Error"] = "Yeni karar adı zorunludur.";
                    return RedirectToAction(nameof(ChangeDecision), new { id });
                }
            }
            else
            {
                TempData["Error"] = "Geçersiz karar değişikliği türü.";
                return RedirectToAction(nameof(ChangeDecision), new { id });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (decisionType == "new")
                {
                    var description = string.IsNullOrWhiteSpace(newDecisionDescription)
                        ? null
                        : newDecisionDescription.Trim();

                    newDecision = new DecisionOption
                    {
                        ArchitectureDecisionId = decision.Id,
                        Name = newDecisionName!.Trim(),
                        InitialDescription = description,
                        CurrentDescription = description
                    };

                    _context.DecisionOptions.Add(newDecision);

                    // Yeni kararın ID'sini oluşturmak için
                    await _context.SaveChangesAsync();
                }

                // Önceki ve yeni kararın açıklamalarını al
                var previousDescription =
                    string.IsNullOrWhiteSpace(previousDecisionDescription)
                        ? null
                        : previousDecisionDescription.Trim();

                var currentNewDescription =
                    string.IsNullOrWhiteSpace(newDecisionDescription)
                        ? null
                        : newDecisionDescription.Trim();

                // Geçmiş kaydı oluştur
                var history = new DecisionHistory
                {
                    ArchitectureDecisionId = decision.Id,

                    PreviousDecisionOptionId = previousDecision.Id,
                    PreviousDescription = previousDescription,

                    NewDecisionOptionId = newDecision!.Id,
                    NewDescription = currentNewDescription,

                    ChangedAt = DateTime.Now
                };

                _context.DecisionHistory.Add(history);

                // Önceki kararın güncel açıklamasını güncelle
                previousDecision.CurrentDescription = previousDescription;

                // Yeni kararın güncel açıklamasını güncelle
                newDecision.CurrentDescription = currentNewDescription;

                // Seçili kararı değiştir
                decision.SelectedDecisionId = newDecision.Id;
                decision.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] = "Alınan karar başarıyla değiştirildi.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Karar değiştirilirken bir hata oluştu.";

                return RedirectToAction(nameof(ChangeDecision), new { id });
            }
        }

    }
}
