using DataQualityEngine.DTOs;
using DataQualityEngine.Services;
using Microsoft.AspNetCore.Mvc;

namespace DataQualityEngine.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ValidationService _service;

        public TransactionController(ValidationService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new TransactionInputDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            TransactionInputDto model,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            List<TransactionInputDto> records = new()
            {
                model
            };

            await _service.ValidateAsync(records, cancellationToken);

            TempData["Success"] =
                "Transaction validation completed successfully.";

            return RedirectToAction("Index", "Batch");
        }
    }
}