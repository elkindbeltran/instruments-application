using Instruments.Domain;

namespace Instruments.Application.Abstractions;

public interface IInstrumentImportRepository
{
    Task AddAsync(InstrumentImport import, IReadOnlyCollection<AnalysisRecord> records, CancellationToken cancellationToken);
    Task<AnalysisRecord?> GetAnalysisAsync(Guid id, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
