using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public class PositiveAmountRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record, IReadOnlyList<TransactionInputDto> batch, int index)
    {
        if (record.Amount <= 0)
            yield return new ValidationIssue
            {
                Field = "Amount",
                Code = "NON_POSITIVE",
                Message = "Amount must be greater than zero."
            };
    }
}

