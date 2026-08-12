using Instruments.Application.Abstractions;
using Instruments.Application.Common;
using Instruments.Domain;
using MediatR;

namespace Instruments.Application.Imports;

public sealed record ImportInstrumentFileCommand(string FileName, Stream Content)
    : IRequest<Result<ImportInstrumentFileResponse>>;

public sealed record ImportInstrumentFileResponse(
    Guid ImportId,
    InstrumentGeneration Generation,
    int ImportedRecords);

internal sealed class ImportInstrumentFileHandler(
    IInstrumentFileParser parser,
    IInstrumentImportRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportInstrumentFileCommand, Result<ImportInstrumentFileResponse>>
{
    public async Task<Result<ImportInstrumentFileResponse>> Handle(
        ImportInstrumentFileCommand request,
        CancellationToken cancellationToken)
    {
        if (!request.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Result<ImportInstrumentFileResponse>.Failure(
                new("file.invalid_extension", "Solo se aceptan archivos CSV."));

        var parsed = await parser.ParseAsync(request.Content, cancellationToken);
        if (parsed.IsFailure)
            return Result<ImportInstrumentFileResponse>.Failure(parsed.Error!);

        var data = parsed.Value!;
        var import = new InstrumentImport(request.FileName, data.Generation, data.Records.Count);

        // Los parsers crean el registro antes de conocer el Id del lote. Se reconstruye
        // el vínculo dentro del repositorio como parte de la misma transacción.
        await repository.AddAsync(import, data.Records, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ImportInstrumentFileResponse>.Success(
            new(import.Id, data.Generation, data.Records.Count));
    }
}
