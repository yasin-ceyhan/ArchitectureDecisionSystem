
using ArchitectureDecisionSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDecisionSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Özet bilgiler
            ViewBag.DecisionCount =
                await _context.ArchitectureDecisions.CountAsync();

            ViewBag.CategoryCount =
                await _context.Categories.CountAsync();

            ViewBag.OptionCount =
                await _context.DecisionOptions.CountAsync();

            ViewBag.HistoryCount =
                await _context.DecisionHistory.CountAsync();

            // Son güncellenen mimari kararlar
            ViewBag.RecentDecisions = await _context.ArchitectureDecisions
                .Include(d => d.Category)
                .Include(d => d.SelectedDecision)
                .OrderByDescending(d => d.UpdatedAt)
                .Take(5)
                .ToListAsync();

            // Son karar deðiþiklikleri
            ViewBag.RecentHistories = await _context.DecisionHistory
                .Include(h => h.ArchitectureDecision)
                .Include(h => h.PreviousDecisionOption)
                .Include(h => h.NewDecisionOption)
                .OrderByDescending(h => h.ChangedAt)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
