using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class TelemetryPipelineTests
{
    [Fact]
    public void Process_InvalidMessage_ReturnsInvalidWithoutRecordingIt()
    {
        var (pipeline, windows, aggregator) = CreatePipeline();
        var message = CreateMessage();
        message.Readings.Clear();

        var outcome = pipeline.Process(message);

        Assert.Equal(ProcessingOutcome.Invalid, outcome);
        Assert.Equal(DateTimeOffset.MinValue, windows.Watermark);
        Assert.Empty(aggregator.Windows);

        message.Readings.Add(new Reading { Metric = Metric.Energy, Value = 1, Unit = "kWh" });
        Assert.Equal(ProcessingOutcome.Accepted, pipeline.Process(message));
    }

    [Fact]
    public void Process_DuplicateMessage_ReturnsDuplicateWithoutUpdatingWindow()
    {
        var (pipeline, windows, aggregator) = CreatePipeline();
        var original = CreateMessage();
        Assert.Equal(ProcessingOutcome.Accepted, pipeline.Process(original));
        var watermark = windows.Watermark;

        var redelivery = CreateMessage(
            messageId: original.MessageId,
            partition: original.Partition + 1,
            offset: original.Offset + 1,
            timestamp: original.Timestamp.AddMinutes(1));

        var outcome = pipeline.Process(redelivery);

        Assert.Equal(ProcessingOutcome.Duplicate, outcome);
        Assert.Equal(watermark, windows.Watermark);
        var window = Assert.Single(aggregator.Windows);
        Assert.Equal(1, window.MessageCount);
    }

    [Fact]
    public void Process_LateMessage_ReturnsLateWithoutAddingToAggregation()
    {
        var (pipeline, windows, aggregator) = CreatePipeline();
        var recent = CreateMessage(timestamp: Utc(2025, 1, 1, 12, 20));
        Assert.Equal(ProcessingOutcome.Accepted, pipeline.Process(recent));

        var late = CreateMessage(
            messageId: "late-message",
            partition: 1,
            offset: 1,
            timestamp: Utc(2025, 1, 1, 12, 1));

        var outcome = pipeline.Process(late);

        Assert.Equal(ProcessingOutcome.Late, outcome);
        Assert.Equal(recent.Timestamp, windows.Watermark);
        var window = Assert.Single(aggregator.Windows);
        Assert.Equal(1, window.MessageCount);
        Assert.Equal(recent.DeviceId, window.DeviceId);
    }

    [Fact]
    public void Process_ValidMessage_NormalizesAndAggregatesReadings()
    {
        var (pipeline, windows, aggregator) = CreatePipeline();
        var message = CreateMessage(timestamp: Utc(2025, 1, 1, 12, 7));
        message.Readings =
        [
            new Reading { Metric = Metric.Energy, Value = 1250, Unit = "Wh" },
            new Reading { Metric = Metric.Power, Value = 2400, Unit = "W" },
            new Reading { Metric = Metric.Temperature, Value = 68, Unit = "F" }
        ];

        var outcome = pipeline.Process(message);

        Assert.Equal(ProcessingOutcome.Accepted, outcome);
        Assert.Equal(message.Timestamp, windows.Watermark);
        var window = Assert.Single(aggregator.Windows);
        Assert.Equal(message.DeviceId, window.DeviceId);
        Assert.Equal(message.SiteId, window.SiteId);
        Assert.Equal(Utc(2025, 1, 1, 12, 0), window.WindowStart);
        Assert.Equal(1, window.MessageCount);
        Assert.Equal(1.25m, window.EnergyKwh);
        Assert.Equal(20m, window.MaxTemperatureC);
        Assert.Equal(2.4m, window.PowerSumKw);
        Assert.Equal(1, window.PowerReadings);
        Assert.Equal(2.4m, window.AveragePowerKw);
    }

    [Fact]
    public void Process_InvalidRedelivery_IsRejectedBeforeDuplicateCheck()
    {
        var (pipeline, _, aggregator) = CreatePipeline();
        var original = CreateMessage();
        Assert.Equal(ProcessingOutcome.Accepted, pipeline.Process(original));
        var invalidRedelivery = CreateMessage(
            messageId: original.MessageId,
            partition: original.Partition + 1,
            offset: original.Offset + 1);
        invalidRedelivery.DeviceId = string.Empty;

        var outcome = pipeline.Process(invalidRedelivery);

        Assert.Equal(ProcessingOutcome.Invalid, outcome);
        Assert.Equal(1, Assert.Single(aggregator.Windows).MessageCount);
    }

    private static (TelemetryPipeline Pipeline, WindowAssigner Windows, DeviceWindowAggregator Aggregator)
        CreatePipeline()
    {
        var windows = new WindowAssigner(TimeSpan.Zero);
        var aggregator = new DeviceWindowAggregator();
        var pipeline = new TelemetryPipeline(
            new MessageValidator(TimeProvider.System),
            new Deduplicator(),
            new UnitNormalizer(),
            windows,
            aggregator);

        return (pipeline, windows, aggregator);
    }

    private static TelemetryMessage CreateMessage(
        string messageId = "message-1",
        int partition = 0,
        long offset = 1,
        DateTimeOffset? timestamp = null)
    {
        return new TelemetryMessage
        {
            MessageId = messageId,
            DeviceId = "device-1",
            SiteId = "site-1",
            Timestamp = timestamp ?? Utc(2025, 1, 1, 12, 7),
            Partition = partition,
            Offset = offset,
            Readings = [new Reading { Metric = Metric.Energy, Value = 1, Unit = "kWh" }]
        };
    }

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);
}
