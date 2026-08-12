namespace Instruments.Domain;

public sealed class AnalysisRecord
{
    private readonly List<DistributionPoint> _distribution = [];

    private AnalysisRecord() { }

    public AnalysisRecord(Guid importId, InstrumentGeneration generation, string sampleName)
    {
        Id = Guid.NewGuid();
        ImportId = importId;
        Generation = generation;
        SampleName = sampleName;
    }

    public Guid Id { get; private set; }
    public Guid ImportId { get; private set; }
    public InstrumentGeneration Generation { get; private set; }
    public string SampleName { get; private set; } = null!;
    public string? SampleSource { get; set; }

    public decimal? D43 { get; set; }
    public decimal? Dx10 { get; set; }
    public decimal? Dx50 { get; set; }
    public decimal? Dx90 { get; set; }
    public decimal? Dx75 { get; set; }
    public decimal? Dx95 { get; set; }

    public decimal? ResultBelow2Micrometres { get; set; }
    public decimal? ResultBelow3Micrometres { get; set; }
    public decimal? ResultBelow10Micrometres { get; set; }
    public decimal? ResultBelow15Micrometres { get; set; }
    public decimal? ResultBelow50Micrometres { get; set; }
    public decimal? ResultBelow100Micrometres { get; set; }
    public decimal? ResultBelow800Micrometres { get; set; }
    public decimal? ResultBelow2000Micrometres { get; set; }

    public string? AccessoryName { get; set; }
    public string? ParticleName { get; set; }
    public decimal? ParticleRefractiveIndex { get; set; }
    public decimal? ParticleAbsorptionIndex { get; set; }
    public string? DispersantName { get; set; }

    public decimal? BackgroundMeasurementTime { get; set; }
    public decimal? SampleMeasurementTime { get; set; }
    public bool? AutoStartMeasurement { get; set; }
    public decimal? ObscurationLowLimit { get; set; }
    public decimal? ObscurationHighLimit { get; set; }
    public decimal? FeedRate { get; set; }
    public decimal? DisperserPressure { get; set; }
    public string? TrayType { get; set; }
    public decimal? StirrerSpeed { get; set; }

    public string? AnalysisModel { get; set; }
    public string? AnalysisSensitivity { get; set; }
    public string? AverageResultRecords { get; set; }

    public string? OperatorName { get; set; }
    public string? InstrumentType { get; set; }
    public string? InstrumentSerialNumber { get; set; }
    public string? MeasurementFileName { get; set; }
    public DateTime? MeasurementDateTime { get; set; }
    public DateTime? AnalysisDateTime { get; set; }
    public int? RecordNumber { get; set; }
    public string? ResultSource { get; set; }
    public decimal? Obscuration { get; set; }

    public IReadOnlyCollection<DistributionPoint> Distribution => _distribution;

    public void AssignToImport(Guid importId) => ImportId = importId;

    public void AddDistributionValue(int ordinal, decimal value) =>
        _distribution.Add(new DistributionPoint(Id, ordinal, value));
}
