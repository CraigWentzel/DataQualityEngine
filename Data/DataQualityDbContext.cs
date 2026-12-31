using DataQualityEngine.Models;
using Microsoft.EntityFrameworkCore;
namespace DataQualityEngine.Data;

public class DataQualityDbContext : DbContext
{
    public DataQualityDbContext(DbContextOptions<DataQualityDbContext> options)
        : base(options) { }
    public DbSet<QualityBatch> QualityBatches => Set<QualityBatch>();
    public DbSet<QualityRecordResult> QualityRecordResults => Set<QualityRecordResult>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QualityBatch>()
            .HasMany(b => b.Results)
            .WithOne(r => r.QualityBatch)
            .HasForeignKey(r => r.QualityBatchId);
    }
}
