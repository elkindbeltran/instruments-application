namespace Instruments.Application.Analyses;

public sealed class MastersizerResultDto
{
    // Ambos: MS2000 "Sample Name" | MS3000 "Sample Name"
    public string? SampleName { get; init; }

    // Ambos: MS2000 "Sample source" | MS3000 "Sample Source"
    public string? SampleSource { get; init; }

    // Ambos: MS2000 "D(4,3)" | MS3000 "D [4;3]"
    public decimal? D43 { get; init; }

    // Ambos: MS2000 "d (0.1)" | MS3000 "Dx (10)"
    public decimal? Dx10 { get; init; }

    // Ambos: MS2000 "d (0.5)" | MS3000 "Dx (50)"
    public decimal? Dx50 { get; init; }

    // Ambos: MS2000 "d (0.9)" | MS3000 "Dx (90)"
    public decimal? Dx90 { get; init; }

    // Ambos: MS2000 "d(0.750)" | MS3000 "Dx (75)"
    public decimal? Dx75 { get; init; }

    // Ambos: MS2000 "d(0.950)" | MS3000 "Dx (95)"
    public decimal? Dx95 { get; init; }

    // Ambos: MS2000 "Result Below 2.000 µm" | MS3000 "Result Below (2) μm"
    public decimal? ResultBelow2Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 3.000 µm" | MS3000 "Result Below (3) μm"
    public decimal? ResultBelow3Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 10.000 µm" | MS3000 "Result Below (10) μm"
    public decimal? ResultBelow10Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 15.000 µm" | MS3000 "Result Below (15) μm"
    public decimal? ResultBelow15Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 50.000 µm" | MS3000 "Result Below (50) μm"
    public decimal? ResultBelow50Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 100.000 µm" | MS3000 "Result Below (100) μm"
    public decimal? ResultBelow100Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 800.000 µm" | MS3000 "Result Below (800) μm"
    public decimal? ResultBelow800Micrometres { get; init; }

    // Ambos: MS2000 "Result Below 2000.000 µm" | MS3000 "Result Below (2000) μm"
    public decimal? ResultBelow2000Micrometres { get; init; }

    // Ambos: MS2000 "Accessory name" | MS3000 "Accessory Name"
    public string? AccessoryName { get; init; }

    // Ambos: MS2000 "Particle name" | MS3000 "Particle Name"
    public string? ParticleName { get; init; }

    // Ambos: MS2000 "Particle refractive index" | MS3000 "Particle Refractive Index"
    public decimal? ParticleRefractiveIndex { get; init; }

    // Ambos: MS2000 "Particle absorption index" | MS3000 "Particle Absorption Index"
    public decimal? ParticleAbsorptionIndex { get; init; }

    // Ambos: MS2000 "Dispersant name" | MS3000 "Dispersant Name"
    public string? DispersantName { get; init; }

    // Ambos: MS2000 "Background integration time" | MS3000 "Background Measurement Time"
    public decimal? BackgroundMeasurementTime { get; init; }

    // Ambos: MS2000 "Measurement integration time demand" | MS3000 "Sample Measurement Time"
    public decimal? SampleMeasurementTime { get; init; }

    // Ambos: MS2000 "Measurement Autostart" | MS3000 "Auto Start Measurement?"
    public bool? AutoStartMeasurement { get; init; }

    // Ambos: MS2000 "Obscuration range - lower" | MS3000 "Obscuration Low Limit"
    public decimal? ObscurationLowLimit { get; init; }

    // Ambos: MS2000 "Obscuration range - upper" | MS3000 "Obscuration High Limit"
    public decimal? ObscurationHighLimit { get; init; }

    // Ambos: MS2000 "Feed rate" | MS3000 "Feed Rate Demand"
    public decimal? FeedRate { get; init; }

    // Ambos: MS2000 "Disperser pressure" | MS3000 "Air Pressure Demand"
    public decimal? DisperserPressure { get; init; }

    // Ambos: MS2000 "Tray type" | MS3000 "Sample Tray Type"
    public string? TrayType { get; init; }

    // Ambos: MS2000 "Stirrer speed" | MS3000 "Stirrer Speed Demand"
    public decimal? StirrerSpeed { get; init; }

    // Ambos: MS2000 "Analysis model " | MS3000 "Analysis Model"
    public string? AnalysisModel { get; init; }

    // Ambos: MS2000 "Analysis sensitivity" | MS3000 "Analysis Sensitivity"
    public string? AnalysisSensitivity { get; init; }

    // Ambos: MS2000 "Average result records" | MS3000 "Average Result Records"
    public string? AverageResultRecords { get; init; }

    // Ambos: MS2000 "Operator name" | MS3000 "Operator Name"
    public string? OperatorName { get; init; }

    // Ambos: MS2000 "Instrument Type" | MS3000 "Instrument Type"
    public string? InstrumentType { get; init; }

    // Ambos: MS2000 "Instrument serial number" | MS3000 "Instrument Serial No."
    public string? InstrumentSerialNumber { get; init; }

    // Ambos: MS2000 "Measurement file name" | MS3000 "File Name"
    public string? MeasurementFileName { get; init; }

    // Ambos: MS2000 "Measurement date and time" | MS3000 "Measurement Date Time"
    public DateTime? MeasurementDateTime { get; init; }

    // Ambos: MS2000 "Analysis date and time" | MS3000 "Analysis Date Time"
    public DateTime? AnalysisDateTime { get; init; }

    // Ambos: MS2000 "Record number" | MS3000 "Original Record Number"
    public int? RecordNumber { get; init; }

    // Ambos: MS2000 "Result source" | MS3000 "Result Source"
    public string? ResultSource { get; init; }

    // Ambos: MS2000 "Obscuration" | MS3000 "Laser Obscuration"
    public decimal? Obscuration { get; init; }

    // Ambos: valores finales de distribución granulométrica.
    public IReadOnlyList<decimal?> ParticleSizeDistribution { get; init; } = [];
}
