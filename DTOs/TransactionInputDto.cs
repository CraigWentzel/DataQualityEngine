using System.ComponentModel.DataAnnotations;
namespace DataQualityEngine.DTOs;

public class TransactionInputDto
{
    public string? SupplierCode { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
}
