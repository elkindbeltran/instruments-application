using Instruments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Instruments.Infrastructure.Persistence;

internal sealed class InstrumentImportConfiguration : IEntityTypeConfiguration<InstrumentImport>
{
    public void Configure(EntityTypeBuilder<InstrumentImport> builder)
    {
        builder.ToTable("InstrumentImports");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.Generation).HasConversion<int>();
        builder.HasIndex(x => x.ImportedAtUtc);
    }
}

internal sealed class AnalysisRecordConfiguration : IEntityTypeConfiguration<AnalysisRecord>
{
    public void Configure(EntityTypeBuilder<AnalysisRecord> builder)
    {
        builder.ToTable("AnalysisRecords");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Generation).HasConversion<int>();
        builder.Property(x => x.SampleName).HasMaxLength(500).IsRequired();

        foreach (var property in builder.Metadata.GetProperties().Where(x => x.ClrType == typeof(string)))
            property.SetMaxLength(property.Name.Contains("FileName", StringComparison.Ordinal) ? 2_048 : 500);

        foreach (var property in builder.Metadata.GetProperties()
                     .Where(x => x.ClrType == typeof(decimal) || x.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(6);
        }

        builder.HasIndex(x => x.ImportId);
        builder.HasIndex(x => new { x.Generation, x.InstrumentSerialNumber });
        builder.HasIndex(x => x.SampleName);
        builder.HasOne<InstrumentImport>().WithMany().HasForeignKey(x => x.ImportId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Distribution).WithOne().HasForeignKey(x => x.AnalysisRecordId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Distribution).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class DistributionPointConfiguration : IEntityTypeConfiguration<DistributionPoint>
{
    public void Configure(EntityTypeBuilder<DistributionPoint> builder)
    {
        builder.ToTable("DistributionPoints");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Value).HasPrecision(18, 6);
        builder.HasIndex(x => new { x.AnalysisRecordId, x.Ordinal }).IsUnique();
    }
}
