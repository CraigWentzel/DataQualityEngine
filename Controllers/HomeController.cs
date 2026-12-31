using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DataQualityEngine.Data;
using DataQualityEngine.Models;

namespace DataQualityEngine.Controllers
{
    public class HomeController : Controller
    {
        private readonly DataQualityDbContext _context;

        public HomeController(DataQualityDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Retrieve totals from existing validation batches
            var totals = await _context.QualityBatches
                .AsNoTracking()
                .GroupBy(x => 1)
                .Select(g => new
                {
                    Total = g.Sum(x => x.Total),
                    Passed = g.Sum(x => x.Passed),
                    Failed = g.Sum(x => x.Failed)
                })
                .FirstOrDefaultAsync();

            int total = totals?.Total ?? 0;
            int passed = totals?.Passed ?? 0;
            int failed = totals?.Failed ?? 0;

            double passPercentage = total > 0
                ? Math.Round((double)passed / total * 100, 2)
                : 0;

            ViewBag.Total = total;
            ViewBag.Passed = passed;
            ViewBag.Failed = failed;
            ViewBag.PassPercentage = passPercentage;

            return View();
        }
    }
}