namespace DataQualityEngine.Models;

public class QualityRecordResult
{
    public int Id { get; set; }
    public int QualityBatchId { get; set; }
    public QualityBatch QualityBatch { get; set; } = null!;
    public int RowNumber { get; set; }
    public string? SupplierCode { get; set; }
    public string? InvoiceNumber { get; set; }
    public bool IsValid { get; set; }
    public string ErrorsJson { get; set; } = "[]";
}

