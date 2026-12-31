using DataQualityEngine.DTOs;
using DataQualityEngine.Models;
namespace DataQualityEngine.Rules;

public interface IValidationRule
{
    IEnumerable<ValidationIssue> Validate(
        TransactionInputDto record,
        IReadOnlyList<TransactionInputDto> batch,
        int index);
}

