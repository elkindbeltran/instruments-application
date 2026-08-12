namespace Instruments.Domain;

public sealed class DistributionPoint
{
    private DistributionPoint() { }

    internal DistributionPoint(Guid analysisRecordId, int ordinal, decimal value)
    {
        Id = Guid.NewGuid();
        AnalysisRecordId = analysisRecordId;
        Ordinal = ordinal;
        Value = value;
    }

    public Guid Id { get; private set; }
    public Guid AnalysisRecordId { get; private set; }
    public int Ordinal { get; private set; }
    public decimal Value { get; private set; }
}
