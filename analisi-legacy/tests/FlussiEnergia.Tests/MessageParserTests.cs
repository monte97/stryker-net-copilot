using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class MessageParserTests
{
    private readonly MessageParser _parser = new();

    [Theory]
    [InlineData("", "payload vuoto")]
    [InlineData(" \t\n", "payload vuoto")]
    [InlineData("{", "json non valido")]
    [InlineData("[]", "atteso un oggetto")]
    [InlineData("null", "atteso un oggetto")]
    [InlineData("42", "atteso un oggetto")]
    public void Parse_RejectsEmptyMalformedOrNonObjectPayloads(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("\"2\"", "schema non valido")]
    [InlineData("1.5", "schema non valido")]
    [InlineData("3", "schema 3 non supportato")]
    [InlineData("-1", "schema -1 non supportato")]
    public void Parse_RejectsInvalidOrUnsupportedSchemas(string schema, string expectedError)
    {
        var message = _parser.Parse($"{{\"schema\":{schema}}}", out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Fact]
    public void Parse_SchemaOneUsesShortKeysAndDefaultsSchemaVersion()
    {
        const string json = """
            {
              "id": "m-1",
              "dev": "inv-7",
              "ts": "2026-03-01T10:00:00+02:00",
              "metric": " ENERGY ",
              "val": 125.50,
              "unit": "Wh"
            }
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(1, message.SchemaVersion);
        Assert.Equal("m-1", message.MessageId);
        Assert.Equal("inv-7", message.DeviceId);
        Assert.Equal(DateTimeOffset.Parse("2026-03-01T10:00:00+02:00"), message.Timestamp);
        var reading = Assert.Single(message.Readings);
        Assert.Equal(Metric.Energy, reading.Metric);
        Assert.Equal(125.50m, reading.Value);
        Assert.Equal("Wh", reading.Unit);
    }

    [Theory]
    [InlineData("energy", Metric.Energy)]
    [InlineData("e", Metric.Energy)]
    [InlineData("temperature", Metric.Temperature)]
    [InlineData("temp", Metric.Temperature)]
    [InlineData("power", Metric.Power)]
    [InlineData("p", Metric.Power)]
    [InlineData("voltage", Metric.Voltage)]
    [InlineData("v", Metric.Voltage)]
    public void Parse_SchemaOneRecognizesMetricNamesAndAliases(string metric, Metric expectedMetric)
    {
        var json = $$"""
            {"id":"m-1","dev":"inv-7","ts":"2026-03-01T10:00:00Z","metric":"{{metric}}","val":12.5}
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(expectedMetric, Assert.Single(message.Readings).Metric);
    }

    [Fact]
    public void Parse_SchemaTwoReadsAllBatchItems()
    {
        const string json = """
            {
              "schema": 2,
              "messageId": "m-2",
              "deviceId": "inv-7",
              "timestamp": "2026-03-01T10:00:05Z",
              "readings": [
                {"m": "e", "v": 125.5, "u": "Wh"},
                {"m": "temp", "v": 41.2, "u": "C"},
                {"m": "p", "v": 700, "u": "W"},
                {"m": "v", "v": 230, "u": "V"}
              ]
            }
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(2, message.SchemaVersion);
        Assert.Equal("m-2", message.MessageId);
        Assert.Equal("inv-7", message.DeviceId);
        Assert.Equal(DateTimeOffset.Parse("2026-03-01T10:00:05Z"), message.Timestamp);
        Assert.Collection(
            message.Readings,
            reading => AssertReading(reading, Metric.Energy, 125.5m, "Wh"),
            reading => AssertReading(reading, Metric.Temperature, 41.2m, "C"),
            reading => AssertReading(reading, Metric.Power, 700m, "W"),
            reading => AssertReading(reading, Metric.Voltage, 230m, "V"));
    }

    [Fact]
    public void Parse_UsesEmptyUnitWhenUnitIsMissingOrNotAString()
    {
        const string json = """
            {"id":"m-1","dev":"inv-7","ts":"2026-03-01T10:00:00Z","metric":"energy","val":1,"unit":7}
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(string.Empty, Assert.Single(message.Readings).Unit);
    }

    [Theory]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "id messaggio mancante")]
    [InlineData("{\"id\":\"m-1\",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "dispositivo mancante")]
    [InlineData("{\"id\":\" \",\"dev\":\"inv-7\",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "id messaggio mancante")]
    [InlineData("{\"id\":\"m-1\",\"dev\":\" \",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "dispositivo mancante")]
    public void Parse_SchemaOneRequiresMessageAndDeviceIds(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":42}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":\"not-a-date\"}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"unrecognized\",\"val\":1}", "metrica sconosciuta: 'unrecognized'")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\"}", "valore mancante per energy")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":\"1\"}", "valore mancante per energy")]
    public void Parse_RejectsInvalidSchemaOneFields(string fields, string expectedError)
    {
        var additionalFields = fields[1..^1];
        var json = "{\"id\":\"m-1\",\"dev\":\"inv-7\"" +
            (additionalFields.Length == 0 ? string.Empty : "," + additionalFields) + "}";

        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{\"schema\":2}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":42}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":\"invalid\"}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\"}", "readings mancante")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":null}", "readings mancante")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[]}", "nessuna lettura")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"other\",\"v\":1}]}", "metrica sconosciuta: 'other'")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"power\"}]}", "valore mancante per power")]
    public void Parse_RejectsInvalidSchemaTwoFields(string fields, string expectedError)
    {
        var json = "{\"messageId\":\"m-2\",\"deviceId\":\"inv-7\"," + fields.TrimStart('{').TrimEnd('}') + "}";

        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{\"schema\":2,\"messageId\":\"\",\"deviceId\":\"inv-7\",\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"energy\",\"v\":1}]}",
        "id messaggio mancante")]
    [InlineData("{\"schema\":2,\"messageId\":\"m-2\",\"deviceId\":\" \",\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"energy\",\"v\":1}]}",
        "dispositivo mancante")]
    public void Parse_SchemaTwoRequiresMessageAndDeviceIds(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    private static void AssertReading(Reading reading, Metric metric, decimal value, string unit)
    {
        Assert.Equal(metric, reading.Metric);
        Assert.Equal(value, reading.Value);
        Assert.Equal(unit, reading.Unit);
    }
}
