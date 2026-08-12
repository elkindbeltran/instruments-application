using System.Globalization;
using System.Text;
using Instruments.Domain;
using Instruments.Infrastructure.Parsing;
using Xunit;

namespace Instruments.Tests;

public sealed class InstrumentFileParserTests
{
    [Fact]
    public async Task ParseAsync_ValidMs2000_MapsCanonicalValues()
    {
        var headers = Enumerable.Range(0, 149).Select(_ => string.Empty).ToArray();
        headers[0] = "Sample Name";
        headers[1] = "Bulk lot type";
        headers[2] = "Sample source";
        headers[5] = "D(4,3)";
        headers[48] = "Result Between User Sizes (Sizes in um)";

        var values = Enumerable.Repeat(string.Empty, 149).ToArray();
        values[0] = "Sample 2000";
        values[1] = "Material A";
        values[2] = "LOT-01";
        values[5] = "5.096";
        for (var index = 49; index < values.Length; index++) values[index] = "0.100000";

        await using var stream = CsvStream(headers, values, ',', Encoding.Latin1);
        var result = await new InstrumentFileParser().ParseAsync(stream, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var record = Assert.Single(result.Value!.Records);
        Assert.Equal(InstrumentGeneration.Mastersizer2000, result.Value.Generation);
        Assert.Equal(5.096m, record.D43);
        Assert.Equal(100, record.Distribution.Count);
    }

    [Fact]
    public async Task ParseAsync_ValidMs3000_RepairsUnquotedD43Header()
    {
        var headers = Enumerable.Range(0, 163).Select(index => $"Column {index}").ToArray();
        headers[0] = "Sample Name";
        headers[5] = "D [4";
        headers[6] = "3]";

        var sizes = Enumerable.Range(0, 101)
            .Select(index => (0.010m + index).ToString("0.000", CultureInfo.GetCultureInfo("sl-SI")))
            .ToArray();
        Array.Copy(sizes, 0, headers, 62, sizes.Length);

        var values = Enumerable.Repeat(string.Empty, 162).ToArray();
        values[0] = "Sample 3000";
        values[5] = "3,506";
        for (var index = 61; index < values.Length; index++) values[index] = "0,25";

        await using var stream = CsvStream(headers, values, ';', Encoding.Unicode);
        var result = await new InstrumentFileParser().ParseAsync(stream, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var record = Assert.Single(result.Value!.Records);
        Assert.Equal(InstrumentGeneration.Mastersizer3000, result.Value.Generation);
        Assert.Equal(3.506m, record.D43);
        Assert.Equal(101, record.Distribution.Count);
        Assert.Equal(0.25m, record.Distribution.OrderBy(x => x.Ordinal).First().Value);
    }

    private static MemoryStream CsvStream(string[] headers, string[] values, char delimiter, Encoding encoding)
    {
        var content = delimiter == ','
            ? string.Join(delimiter, headers.Select(Quote)) + "\r\n" + string.Join(delimiter, values.Select(Quote))
            : string.Join(delimiter, headers) + "\r\n" + string.Join(delimiter, values);
        var preamble = encoding.GetPreamble();
        var body = encoding.GetBytes(content);
        return new MemoryStream([.. preamble, .. body]);
    }

    private static string Quote(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
