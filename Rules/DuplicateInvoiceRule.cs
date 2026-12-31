using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public class DuplicateInvoiceRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record, IReadOnlyList<TransactionInputDto> batch, int index)
    {
        string? invoice = record.InvoiceNumber?.Trim();
        if (string.IsNullOrWhiteSpace(invoice)) yield break;
        for (int i = 0; i < index; i++)
        {
            if (string.Equals(batch[i].InvoiceNumber?.Trim(), invoice,
                StringComparison.OrdinalIgnoreCase))
            {
                yield return new ValidationIssue
                {
                    Field = "InvoiceNumber",
                    Code = "DUPLICATE",
                    Message = "Duplicate invoice in this batch."
                };
                yield break;
            }
        }
    }
}

