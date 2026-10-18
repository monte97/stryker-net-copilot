using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class UnitNormalizerTests
{
    [Theory]
    [InlineData(Metric.Energy, "Wh", 2500, 2.5, "kWh")]
    [InlineData(Metric.Energy, "kWh", 2.5, 2.5, "kWh")]
    [InlineData(Metric.Power, "W", 1250, 1.25, "kW")]
    [InlineData(Metric.Power, "kW", 1.25, 1.25, "kW")]
    [InlineData(Metric.Temperature, "F", 32, 0, "C")]
    [InlineData(Metric.Temperature, "F", 212, 100, "C")]
    [InlineData(Metric.Temperature, "F", -40, -40, "C")]
    [InlineData(Metric.Temperature, "C", 21.5, 21.5, "C")]
    public void Normalize_ReadingWithSupportedUnit_ConvertsValueAndUnit(
        Metric metric,
        string unit,
        decimal value,
        decimal expectedValue,
        string expectedUnit)
    {
        var reading = new Reading { Metric = metric, Unit = unit, Value = value };

        var normalized = new UnitNormalizer().Normalize(reading);

        Assert.NotSame(reading, normalized);
        Assert.Equal(metric, normalized.Metric);
        Assert.Equal(expectedValue, normalized.Value);
        Assert.Equal(expectedUnit, normalized.Unit);
    }

    [Theory]
    [InlineData(Metric.Energy, "W")]
    [InlineData(Metric.Energy, "F")]
    [InlineData(Metric.Power, "Wh")]
    [InlineData(Metric.Power, "C")]
    [InlineData(Metric.Temperature, "Wh")]
    [InlineData(Metric.Temperature, "W")]
    [InlineData(Metric.Temperature, "K")]
    [InlineData(Metric.Temperature, "")]
    [InlineData((Metric)99, "kWh")]
    public void Normalize_ReadingWithUnsupportedUnit_ThrowsArgumentException(Metric metric, string unit)
    {
        var reading = new Reading { Metric = metric, Unit = unit, Value = 1 };

        var exception = Assert.Throws<ArgumentException>(() => new UnitNormalizer().Normalize(reading));

        Assert.Equal($"Unità {unit} non supportata per {metric}", exception.Message);
    }

    [Fact]
    public void Normalize_MessagePreservesMetadataAndNormalizesEveryReading()
    {
        var timestamp = new DateTimeOffset(2026, 10, 19, 12, 30, 0, TimeSpan.Zero);
        var firstReading = new Reading { Metric = Metric.Energy, Value = 1500, Unit = "Wh" };
        var secondReading = new Reading { Metric = Metric.Temperature, Value = 68, Unit = "F" };
        var message = new TelemetryMessage
        {
            MessageId = "message-1",
            DeviceId = "device-1",
            SiteId = "site-1",
            Timestamp = timestamp,
            Partition = 3,
            Offset = 42,
            Readings = new List<Reading> { firstReading, secondReading }
        };

        var normalized = new UnitNormalizer().Normalize(message);

        Assert.NotSame(message, normalized);
        Assert.Equal(message.MessageId, normalized.MessageId);
        Assert.Equal(message.DeviceId, normalized.DeviceId);
        Assert.Equal(message.SiteId, normalized.SiteId);
        Assert.Equal(timestamp, normalized.Timestamp);
        Assert.Equal(message.Partition, normalized.Partition);
        Assert.Equal(message.Offset, normalized.Offset);
        Assert.NotSame(message.Readings, normalized.Readings);
        Assert.Collection(
            normalized.Readings,
            reading =>
            {
                Assert.NotSame(firstReading, reading);
                Assert.Equal(Metric.Energy, reading.Metric);
                Assert.Equal(1.5m, reading.Value);
                Assert.Equal("kWh", reading.Unit);
            },
            reading =>
            {
                Assert.NotSame(secondReading, reading);
                Assert.Equal(Metric.Temperature, reading.Metric);
                Assert.Equal(20m, reading.Value);
                Assert.Equal("C", reading.Unit);
            });

        Assert.Equal(1500m, firstReading.Value);
        Assert.Equal("Wh", firstReading.Unit);
        Assert.Equal(68m, secondReading.Value);
        Assert.Equal("F", secondReading.Unit);
    }

    [Fact]
    public void Normalize_MessageWithNoReadings_ReturnsMessageWithEmptyReadings()
    {
        var message = new TelemetryMessage { Readings = new List<Reading>() };

        var normalized = new UnitNormalizer().Normalize(message);

        Assert.NotSame(message, normalized);
        Assert.Empty(normalized.Readings);
    }

    [Fact]
    public void Normalize_MessageWithUnsupportedReading_ThrowsArgumentException()
    {
        var message = new TelemetryMessage
        {
            Readings = new List<Reading>
            {
                new() { Metric = Metric.Energy, Value = 1, Unit = "kWh" },
                new() { Metric = Metric.Power, Value = 1, Unit = "Wh" }
            }
        };

        Assert.Throws<ArgumentException>(() => new UnitNormalizer().Normalize(message));
    }
}
