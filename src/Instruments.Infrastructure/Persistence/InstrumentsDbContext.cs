using Instruments.Domain;
using Microsoft.EntityFrameworkCore;

namespace Instruments.Infrastructure.Persistence;

public sealed class InstrumentsDbContext(DbContextOptions<InstrumentsDbContext> options) : DbContext(options)
{
    public DbSet<InstrumentImport> Imports => Set<InstrumentImport>();
    public DbSet<AnalysisRecord> Analyses => Set<AnalysisRecord>();
    public DbSet<DistributionPoint> DistributionPoints => Set<DistributionPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InstrumentsDbContext).Assembly);
}
