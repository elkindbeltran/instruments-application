namespace Instruments.Domain;

public sealed class InstrumentImport
{
    private InstrumentImport() { }

    public InstrumentImport(string fileName, InstrumentGeneration generation, int recordCount)
    {
        Id = Guid.NewGuid();
        FileName = fileName;
        Generation = generation;
        RecordCount = recordCount;
        ImportedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string FileName { get; private set; } = null!;
    public InstrumentGeneration Generation { get; private set; }
    public int RecordCount { get; private set; }
    public DateTime ImportedAtUtc { get; private set; }
}
