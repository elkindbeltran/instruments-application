using Instruments.Application.Common;
using Instruments.Domain;

namespace Instruments.Application.Abstractions;

public interface IInstrumentFileParser
{
    Task<Result<ParsedInstrumentFile>> ParseAsync(Stream stream, CancellationToken cancellationToken);
}

public sealed record ParsedInstrumentFile(
    InstrumentGeneration Generation,
    IReadOnlyCollection<AnalysisRecord> Records);
