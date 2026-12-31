namespace DataQualityEngine.DTOs;

public class ValidationRequest
{
    public List<TransactionInputDto> Records { get; set; } = new();
}

