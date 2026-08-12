using Instruments.Application.Abstractions;
using Instruments.Application.Common;
using MediatR;

namespace Instruments.Application.Analyses;

public sealed record GetAnalysisQuery(Guid Id) : IRequest<Result<MastersizerResultDto>>;

internal sealed class GetAnalysisHandler(IInstrumentImportRepository repository)
    : IRequestHandler<GetAnalysisQuery, Result<MastersizerResultDto>>
{
    public async Task<Result<MastersizerResultDto>> Handle(
        GetAnalysisQuery request,
        CancellationToken cancellationToken)
    {
        var record = await repository.GetAnalysisAsync(request.Id, cancellationToken);
        if (record is null)
            return Result<MastersizerResultDto>.Failure(
                new("analysis.not_found", "El análisis solicitado no existe.", ErrorType.NotFound));

        return Result<MastersizerResultDto>.Success(new()
        {
            SampleName = record.SampleName,
            SampleSource = record.SampleSource,
            D43 = record.D43,
            Dx10 = record.Dx10,
            Dx50 = record.Dx50,
            Dx90 = record.Dx90,
            Dx75 = record.Dx75,
            Dx95 = record.Dx95,
            ResultBelow2Micrometres = record.ResultBelow2Micrometres,
            ResultBelow3Micrometres = record.ResultBelow3Micrometres,
            ResultBelow10Micrometres = record.ResultBelow10Micrometres,
            ResultBelow15Micrometres = record.ResultBelow15Micrometres,
            ResultBelow50Micrometres = record.ResultBelow50Micrometres,
            ResultBelow100Micrometres = record.ResultBelow100Micrometres,
            ResultBelow800Micrometres = record.ResultBelow800Micrometres,
            ResultBelow2000Micrometres = record.ResultBelow2000Micrometres,
            AccessoryName = record.AccessoryName,
            ParticleName = record.ParticleName,
            ParticleRefractiveIndex = record.ParticleRefractiveIndex,
            ParticleAbsorptionIndex = record.ParticleAbsorptionIndex,
            DispersantName = record.DispersantName,
            BackgroundMeasurementTime = record.BackgroundMeasurementTime,
            SampleMeasurementTime = record.SampleMeasurementTime,
            AutoStartMeasurement = record.AutoStartMeasurement,
            ObscurationLowLimit = record.ObscurationLowLimit,
            ObscurationHighLimit = record.ObscurationHighLimit,
            FeedRate = record.FeedRate,
            DisperserPressure = record.DisperserPressure,
            TrayType = record.TrayType,
            StirrerSpeed = record.StirrerSpeed,
            AnalysisModel = record.AnalysisModel,
            AnalysisSensitivity = record.AnalysisSensitivity,
            AverageResultRecords = record.AverageResultRecords,
            OperatorName = record.OperatorName,
            InstrumentType = record.InstrumentType,
            InstrumentSerialNumber = record.InstrumentSerialNumber,
            MeasurementFileName = record.MeasurementFileName,
            MeasurementDateTime = record.MeasurementDateTime,
            AnalysisDateTime = record.AnalysisDateTime,
            RecordNumber = record.RecordNumber,
            ResultSource = record.ResultSource,
            Obscuration = record.Obscuration,
            ParticleSizeDistribution = record.Distribution
                .OrderBy(point => point.Ordinal)
                .Select(point => (decimal?)point.Value)
                .ToArray()
        });
    }
}
