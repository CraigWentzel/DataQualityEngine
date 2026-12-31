using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public class SupplierCodeRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record, IReadOnlyList<TransactionInputDto> batch, int index)
    {
        if (string.IsNullOrWhiteSpace(record.SupplierCode))
            yield return new ValidationIssue
            {
                Field = "SupplierCode",
                Code = "REQUIRED",
                Message = "Supplier code is required."
            };
    }
}

