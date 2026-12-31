using DataQualityEngine.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataQualityEngine.Controllers
{
    public class BatchController : Controller
    {
        private readonly DataQualityDbContext _context;

        public BatchController(DataQualityDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var batches = await _context.QualityBatches
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedUtc)
                .ToListAsync();

            return View(batches);
        }

        public async Task<IActionResult> Details(int id)
        {
            var batch = await _context.QualityBatches
                .AsNoTracking()
                .Include(x => x.Results)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (batch == null)
            {
                return NotFound();
            }

            return View(batch);
        }
    }
}