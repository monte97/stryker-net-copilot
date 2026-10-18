using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class MessageValidatorTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 19, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Validate_ValidMessage_ReturnsValid()
    {
        var result = CreateValidator().Validate(CreateMessage());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("", "MessageId mancante")]
    [InlineData(" ", "MessageId mancante")]
    public void Validate_MissingMessageId_ReturnsError(string messageId, string expectedError)
    {
        var message = CreateMessage();
        message.MessageId = messageId;

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Contains(expectedError, result.Errors);
    }

    [Theory]
    [InlineData("", "DeviceId mancante")]
    [InlineData("   ", "DeviceId mancante")]
    public void Validate_MissingDeviceId_ReturnsError(string deviceId, string expectedError)
    {
        var message = CreateMessage();
        message.DeviceId = deviceId;

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Contains(expectedError, result.Errors);
    }

    [Theory]
    [InlineData("", "SiteId mancante")]
    [InlineData("\t", "SiteId mancante")]
    public void Validate_MissingSiteId_ReturnsError(string siteId, string expectedError)
    {
        var message = CreateMessage();
        message.SiteId = siteId;

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Contains(expectedError, result.Errors);
    }

    [Fact]
    public void Validate_TimestampMoreThanFiveMinutesInFuture_ReturnsError()
    {
        var message = CreateMessage();
        message.Timestamp = Now.AddMinutes(5).AddTicks(1);

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(new[] { "Timestamp nel futuro" }, result.Errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(-60)]
    public void Validate_TimestampAtOrWithinAllowedRange_ReturnsValid(int minutesFromNow)
    {
        var message = CreateMessage();
        message.Timestamp = Now.AddMinutes(minutesFromNow);

        var result = CreateValidator().Validate(message);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_NullReadings_ReturnsNoReadingsError()
    {
        var message = CreateMessage();
        message.Readings = null!;

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(new[] { "Nessuna lettura" }, result.Errors);
    }

    [Fact]
    public void Validate_EmptyReadings_ReturnsNoReadingsError()
    {
        var message = CreateMessage();
        message.Readings.Clear();

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(new[] { "Nessuna lettura" }, result.Errors);
    }

    [Theory]
    [InlineData(Metric.Energy, -0.01, "kWh", "Energia negativa")]
    [InlineData(Metric.Power, -0.01, "kW", "Potenza negativa")]
    public void Validate_NegativeEnergyOrPower_ReturnsError(
        Metric metric,
        decimal value,
        string unit,
        string expectedError)
    {
        var message = CreateMessage(new Reading { Metric = metric, Value = value, Unit = unit });

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(new[] { expectedError }, result.Errors);
    }

    [Theory]
    [InlineData(Metric.Energy, 0, "kWh")]
    [InlineData(Metric.Energy, 1, "kWh")]
    [InlineData(Metric.Power, 0, "kW")]
    [InlineData(Metric.Power, 1, "kW")]
    public void Validate_NonNegativeEnergyOrPower_ReturnsValid(Metric metric, decimal value, string unit)
    {
        var message = CreateMessage(new Reading { Metric = metric, Value = value, Unit = unit });

        var result = CreateValidator().Validate(message);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(-50)]
    [InlineData(0)]
    [InlineData(150)]
    public void Validate_CelsiusTemperatureAtBounds_ReturnsValid(decimal value)
    {
        var message = CreateMessage(new Reading { Metric = Metric.Temperature, Value = value, Unit = "C" });

        var result = CreateValidator().Validate(message);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(-50.01)]
    [InlineData(150.01)]
    public void Validate_CelsiusTemperatureOutsideBounds_ReturnsError(decimal value)
    {
        var message = CreateMessage(new Reading { Metric = Metric.Temperature, Value = value, Unit = "C" });

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(new[] { "Temperatura fuori scala" }, result.Errors);
    }

    [Theory]
    [InlineData("F", -100)]
    [InlineData("K", 1000)]
    [InlineData("", 151)]
    public void Validate_NonCelsiusTemperature_IsNotRangeChecked(string unit, decimal value)
    {
        var message = CreateMessage(new Reading { Metric = Metric.Temperature, Value = value, Unit = unit });

        var result = CreateValidator().Validate(message);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_MultipleInvalidReadings_ReturnsAllErrors()
    {
        var message = CreateMessage(
            new Reading { Metric = Metric.Energy, Value = -1 },
            new Reading { Metric = Metric.Power, Value = -1 },
            new Reading { Metric = Metric.Temperature, Value = 151, Unit = "C" },
            new Reading { Metric = Metric.Temperature, Value = -51, Unit = "C" });

        var result = CreateValidator().Validate(message);

        Assert.False(result.IsValid);
        Assert.Equal(
            new[]
            {
                "Energia negativa",
                "Potenza negativa",
                "Temperatura fuori scala",
                "Temperatura fuori scala"
            },
            result.Errors);
    }

    private static MessageValidator CreateValidator() =>
        new(new FrozenTimeProvider(Now));

    private static TelemetryMessage CreateMessage(params Reading[] readings) =>
        new()
        {
            MessageId = "message-1",
            DeviceId = "device-1",
            SiteId = "site-1",
            Timestamp = Now,
            Readings = readings.Length == 0
                ? new List<Reading> { new() { Metric = Metric.Energy, Value = 1, Unit = "kWh" } }
                : readings.ToList()
        };

    private sealed class FrozenTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
