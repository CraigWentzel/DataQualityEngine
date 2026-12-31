using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public class InvoiceNumberRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record, IReadOnlyList<TransactionInputDto> batch, int index)
    {
        if (string.IsNullOrWhiteSpace(record.InvoiceNumber))
            yield return new ValidationIssue
            {
                Field = "InvoiceNumber",
                Code = "REQUIRED",
                Message = "Invoice number is required."
            };
    }
}
