using System.Globalization;
using System.Text;
using Instruments.Application.Abstractions;
using Instruments.Application.Common;
using Instruments.Domain;

namespace Instruments.Infrastructure.Parsing;

public sealed class InstrumentFileParser : IInstrumentFileParser
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly CultureInfo Slovenian = CultureInfo.GetCultureInfo("sl-SI");

    public async Task<Result<ParsedInstrumentFile>> ParseAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (!stream.CanRead)
            return Failure("file.unreadable", "No fue posible leer el archivo.");

        try
        {
            var prefix = new byte[2];
            var read = await stream.ReadAsync(prefix, cancellationToken);
            if (stream.CanSeek) stream.Position = 0;
            var isUtf16 = read == 2 && prefix[0] == 0xFF && prefix[1] == 0xFE;

            return isUtf16
                ? await ParseMs3000Async(stream, cancellationToken)
                : await ParseMs2000Async(stream, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or DecoderFallbackException or FormatException)
        {
            return Failure("file.invalid", $"El CSV no tiene un formato válido: {exception.Message}");
        }
    }

    private static async Task<Result<ParsedInstrumentFile>> ParseMs2000Async(Stream stream, CancellationToken token)
    {
        var rows = await DelimitedText.ReadAsync(stream, ',', Encoding.Latin1, token);
        if (rows.Count < 2 || rows[0].Length < 49 || !rows[0][0].Equals("Sample Name", StringComparison.OrdinalIgnoreCase))
            return Failure("file.unknown_format", "No se reconoció un archivo Mastersizer 2000.");

        var headers = rows[0];
        var results = new List<AnalysisRecord>();
        foreach (var values in rows.Skip(1))
        {
            if (values.Length != headers.Length)
                return Failure("file.column_count", "Una fila de MS2000 no coincide con sus 149 columnas.");

            var record = BuildCommon(values, InstrumentGeneration.Mastersizer2000, Invariant);
            record.AccessoryName = Value(values, 19);
            record.ParticleName = Value(values, 21);
            record.ParticleRefractiveIndex = Decimal(Value(values, 22), Invariant);
            record.ParticleAbsorptionIndex = Decimal(Value(values, 23), Invariant);
            record.DispersantName = Value(values, 24);
            record.BackgroundMeasurementTime = Decimal(Value(values, 25), Invariant);
            record.SampleMeasurementTime = Decimal(Value(values, 26), Invariant);
            record.AutoStartMeasurement = Boolean(Value(values, 27));
            record.ObscurationLowLimit = Decimal(Value(values, 29), Invariant);
            record.ObscurationHighLimit = Decimal(Value(values, 30), Invariant);
            record.FeedRate = Decimal(Value(values, 31), Invariant);
            record.DisperserPressure = Decimal(Value(values, 32), Invariant);
            record.TrayType = Value(values, 33);
            record.StirrerSpeed = Decimal(Value(values, 34), Invariant);
            record.AnalysisModel = Value(values, 35);
            record.AnalysisSensitivity = Value(values, 36);
            record.AverageResultRecords = Value(values, 38);
            record.OperatorName = Value(values, 39);
            record.InstrumentType = Value(values, 40);
            record.InstrumentSerialNumber = Value(values, 41);
            record.MeasurementFileName = Value(values, 42);
            record.MeasurementDateTime = Date(Value(values, 43));
            record.AnalysisDateTime = Date(Value(values, 44));
            record.RecordNumber = Integer(Value(values, 45));
            record.ResultSource = Value(values, 46);
            record.Obscuration = Decimal(Value(values, 47), Invariant);

            // La columna 49 es un encabezado de grupo sin valor. Los 100 bins no tienen etiqueta.
            for (var index = 49; index < values.Length; index++)
                if (Decimal(Value(values, index), Invariant) is { } volume)
                    record.AddDistributionValue(index - 49, volume);
            results.Add(record);
        }

        return Result<ParsedInstrumentFile>.Success(new(InstrumentGeneration.Mastersizer2000, results));
    }

    private static async Task<Result<ParsedInstrumentFile>> ParseMs3000Async(Stream stream, CancellationToken token)
    {
        var rows = await DelimitedText.ReadAsync(stream, ';', Encoding.Unicode, token);
        if (rows.Count < 2 || rows[0].Length < 62 || !rows[0][0].Equals("Sample Name", StringComparison.OrdinalIgnoreCase))
            return Failure("file.unknown_format", "No se reconoció un archivo Mastersizer 3000.");

        // El fabricante exporta D [4;3] sin comillas: el punto y coma se interpreta como delimitador.
        var sourceHeaders = rows[0];
        if (sourceHeaders.Length == 163 && sourceHeaders[5] == "D [4" && sourceHeaders[6] == "3]")
            sourceHeaders = [.. sourceHeaders[..5], "D [4;3]", .. sourceHeaders[7..]];

        var results = new List<AnalysisRecord>();
        foreach (var values in rows.Skip(1))
        {
            if (values.Length != sourceHeaders.Length)
                return Failure("file.column_count", "Una fila de MS3000 no coincide con sus 162 columnas corregidas.");

            var record = BuildCommon(values, InstrumentGeneration.Mastersizer3000, Slovenian);
            record.AccessoryName = Value(values, 20);
            record.ParticleName = Value(values, 23);
            record.ParticleRefractiveIndex = Decimal(Value(values, 24), Slovenian);
            record.ParticleAbsorptionIndex = Decimal(Value(values, 25), Slovenian);
            record.DispersantName = Value(values, 26);
            record.BackgroundMeasurementTime = Decimal(Value(values, 28), Slovenian);
            record.SampleMeasurementTime = Decimal(Value(values, 29), Slovenian);
            record.AutoStartMeasurement = Boolean(Value(values, 31));
            record.ObscurationLowLimit = Decimal(Value(values, 34), Slovenian);
            record.ObscurationHighLimit = Decimal(Value(values, 35), Slovenian);
            record.FeedRate = Decimal(Value(values, 36), Slovenian);
            record.DisperserPressure = Decimal(Value(values, 37), Slovenian);
            record.TrayType = Value(values, 39);
            record.StirrerSpeed = Decimal(Value(values, 41), Slovenian);
            record.AnalysisModel = Value(values, 44);
            record.AnalysisSensitivity = Value(values, 47);
            record.AverageResultRecords = Value(values, 50);
            record.OperatorName = Value(values, 51);
            record.InstrumentType = Value(values, 53);
            record.InstrumentSerialNumber = Value(values, 54);
            record.MeasurementFileName = Value(values, 55);
            record.MeasurementDateTime = Date(Value(values, 56));
            record.AnalysisDateTime = Date(Value(values, 57));
            record.RecordNumber = Integer(Value(values, 58));
            record.ResultSource = Value(values, 59);
            record.Obscuration = Decimal(Value(values, 60), Slovenian);

            for (var index = 61; index < values.Length; index++)
            {
                var volume = Decimal(Value(values, index), Slovenian);
                if (volume is not null) record.AddDistributionValue(index - 61, volume.Value);
            }
            results.Add(record);
        }

        return Result<ParsedInstrumentFile>.Success(new(InstrumentGeneration.Mastersizer3000, results));
    }

    private static AnalysisRecord BuildCommon(string[] values, InstrumentGeneration generation, CultureInfo culture)
    {
        var record = new AnalysisRecord(Guid.Empty, generation, Value(values, 0) ?? "(sin nombre)")
        {
            SampleSource = Value(values, 2), D43 = Decimal(Value(values, 5), culture),
            Dx10 = Decimal(Value(values, 6), culture), Dx50 = Decimal(Value(values, 7), culture),
            Dx90 = Decimal(Value(values, 8), culture), ResultBelow15Micrometres = Decimal(Value(values, 9), culture),
            ResultBelow50Micrometres = Decimal(Value(values, 10), culture), ResultBelow100Micrometres = Decimal(Value(values, 11), culture),
            ResultBelow2000Micrometres = Decimal(Value(values, 12), culture), ResultBelow800Micrometres = Decimal(Value(values, 13), culture),
            ResultBelow10Micrometres = Decimal(Value(values, 14), culture), ResultBelow3Micrometres = Decimal(Value(values, 15), culture),
            ResultBelow2Micrometres = Decimal(Value(values, 16), culture), Dx75 = Decimal(Value(values, 17), culture),
            Dx95 = Decimal(Value(values, 18), culture)
        };
        return record;
    }

    private static string? Value(string[] values, int index) =>
        index < values.Length && !string.IsNullOrWhiteSpace(values[index]) ? values[index].Trim() : null;

    private static decimal? Decimal(string? value, CultureInfo culture) =>
        decimal.TryParse(value, NumberStyles.Float, culture, out var result) ? result : null;

    private static int? Integer(string? value) => int.TryParse(value, out var result) ? result : null;

    private static bool? Boolean(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        "YES" or "ON" or "TRUE" or "1" => true,
        "NO" or "OFF" or "FALSE" or "0" => false,
        _ => null
    };

    private static DateTime? Date(string? value) =>
        DateTime.TryParse(value, Slovenian, DateTimeStyles.AllowWhiteSpaces, out var result)
            ? DateTime.SpecifyKind(result, DateTimeKind.Unspecified)
            : null;

    private static Result<ParsedInstrumentFile> Failure(string code, string description) =>
        Result<ParsedInstrumentFile>.Failure(new(code, description));
}
