using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public class TransactionDateRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record, IReadOnlyList<TransactionInputDto> batch, int index)
    {
        if (record.TransactionDate == default ||
            record.TransactionDate.Date > DateTime.UtcNow.Date)
            yield return new ValidationIssue
            {
                Field = "TransactionDate",
                Code = "INVALID_DATE",
                Message = "Date is missing or in the future."
            };
    }
}

