namespace DataQualityEngine.Models
{
    public class QualityBatch
    {
        public int Id { get; set; }
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
        public int Total { get; set; }
        public int Passed { get; set; }
        public int Failed { get; set; }
        public List<QualityRecordResult> Results { get; set; } = new();
    }

}