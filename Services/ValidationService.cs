using System.Text.Json;
using DataQualityEngine.Data;
using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
using DataQualityEngine.Rules;
using Microsoft.EntityFrameworkCore;
namespace DataQualityEngine.Services;

public class ValidationService
{
    private readonly DataQualityDbContext _db;
    private readonly IEnumerable<IValidationRule> _rules;
    public ValidationService(DataQualityDbContext db, IEnumerable<IValidationRule> rules)
    {
        _db = db;
        _rules = rules;
    }
    public async Task<object> ValidateAsync(
        List<TransactionInputDto> records, CancellationToken cancellationToken)
    {
        QualityBatch batch = new() { Total = records.Count };
        for (int i = 0; i < records.Count; i++)
        {
            TransactionInputDto record = records[i];
            List<ValidationIssue> issues = _rules
                .SelectMany(rule => rule.Validate(record, records, i)).ToList();
            bool valid = issues.Count == 0;
            if (valid) batch.Passed++; else batch.Failed++;
            batch.Results.Add(new QualityRecordResult
            {
                RowNumber = i + 1,
                SupplierCode = record.SupplierCode,
                InvoiceNumber = record.InvoiceNumber,
                IsValid = valid,
                ErrorsJson = JsonSerializer.Serialize(issues)
            });
        }
        _db.QualityBatches.Add(batch);
        await _db.SaveChangesAsync(cancellationToken);
        return new
        {
            batch.Id,
            batch.Total,
            batch.Passed,
            batch.Failed,
            Results = batch.Results.Select(r => new
            {
                r.RowNumber,
                r.IsValid,
                Errors = JsonSerializer.Deserialize<List<ValidationIssue>>(r.ErrorsJson)
            })
        };
    }
    public async Task<QualityBatch?> GetBatchAsync(int id, CancellationToken ct)
    {
        return await _db.QualityBatches.Include(b => b.Results)
            .AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
    }
    public async Task<object> GetSummaryAsync(CancellationToken ct)
    {
        int total = await _db.QualityBatches.SumAsync(b => (int?)b.Total, ct) ?? 0;
        int passed = await _db.QualityBatches.SumAsync(b => (int?)b.Passed, ct) ?? 0;
        return new
        {
            Total = total,
            Passed = passed,
            Failed = total - passed,
            PassPercentage = total == 0 ? 0 : Math.Round(passed * 100.0 / total, 2)
        };
    }
}

