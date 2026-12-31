using DataQualityEngine.DTOs;
using DataQualityEngine.Services;
using Microsoft.AspNetCore.Mvc;
namespace DataQualityEngine.Controllers;

[ApiController]
[Route("api/quality")]
public class QualityController : ControllerBase
{
    private readonly ValidationService _service;
    public QualityController(ValidationService service) => _service = service;
    [HttpPost("validate")]
    public async Task<IActionResult> Validate(
        [FromBody] ValidationRequest request, CancellationToken ct)
    {
        if (request?.Records == null || request.Records.Count == 0)
            return BadRequest("Supply at least one record.");
        return Ok(await _service.ValidateAsync(request.Records, ct));
    }
    [HttpGet("batches/{id:int}")]
    public async Task<IActionResult> Batch(int id, CancellationToken ct)
    {
        var batch = await _service.GetBatchAsync(id, ct);
        return batch == null ? NotFound() : Ok(batch);
    }
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
        => Ok(await _service.GetSummaryAsync(ct));
}

