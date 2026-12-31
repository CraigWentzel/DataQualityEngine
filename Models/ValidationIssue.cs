namespace DataQualityEngine.Models;

public class ValidationIssue
{
    public string Field { get; set; } = "";
    public string Code { get; set; } = "";
    public string Message { get; set; } = "";
}
