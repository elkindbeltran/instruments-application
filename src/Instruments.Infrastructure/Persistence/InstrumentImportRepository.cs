using Instruments.Application.Abstractions;
using Instruments.Domain;
using Microsoft.EntityFrameworkCore;

namespace Instruments.Infrastructure.Persistence;

internal sealed class InstrumentImportRepository(InstrumentsDbContext dbContext) : IInstrumentImportRepository
{
    public async Task AddAsync(
        InstrumentImport import,
        IReadOnlyCollection<AnalysisRecord> records,
        CancellationToken cancellationToken)
    {
        foreach (var record in records) record.AssignToImport(import.Id);
        await dbContext.Imports.AddAsync(import, cancellationToken);
        await dbContext.Analyses.AddRangeAsync(records, cancellationToken);
    }

    public Task<AnalysisRecord?> GetAnalysisAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Analyses.AsNoTracking()
            .Include(x => x.Distribution)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}

internal sealed class UnitOfWork(InstrumentsDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
