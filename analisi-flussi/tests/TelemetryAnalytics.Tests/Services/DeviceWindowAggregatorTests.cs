using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class DeviceWindowAggregatorTests
{
    [Fact]
    public void Windows_WithoutMessages_IsEmpty()
    {
        var aggregator = new DeviceWindowAggregator();

        Assert.Empty(aggregator.Windows);
    }

    [Fact]
    public void Add_FirstMessage_CreatesWindowWithMetadataAndAggregatesReadings()
    {
        var aggregator = new DeviceWindowAggregator();
        var windowStart = Utc(2026, 10, 19, 12, 0);
        var message = CreateMessage(
            "device-1",
            "site-1",
            new Reading { Metric = Metric.Energy, Value = 2.5m },
            new Reading { Metric = Metric.Temperature, Value = 18m },
            new Reading { Metric = Metric.Power, Value = 3m },
            new Reading { Metric = Metric.Power, Value = 5m });

        aggregator.Add(message, windowStart);

        var window = Assert.Single(aggregator.Windows);
        Assert.Equal("device-1", window.DeviceId);
        Assert.Equal("site-1", window.SiteId);
        Assert.Equal(windowStart, window.WindowStart);
        Assert.Equal(1, window.MessageCount);
        Assert.Equal(2.5m, window.EnergyKwh);
        Assert.Equal(18m, window.MaxTemperatureC);
        Assert.Equal(8m, window.PowerSumKw);
        Assert.Equal(2, window.PowerReadings);
        Assert.Equal(4m, window.AveragePowerKw);
    }

    [Fact]
    public void Add_MultipleMessagesForSameDeviceAndWindow_AccumulatesAndKeepsMaximumTemperature()
    {
        var aggregator = new DeviceWindowAggregator();
        var windowStart = Utc(2026, 10, 19, 12, 0);
        aggregator.Add(
            CreateMessage(
                "device-1",
                "site-1",
                new Reading { Metric = Metric.Energy, Value = 2m },
                new Reading { Metric = Metric.Temperature, Value = 24m },
                new Reading { Metric = Metric.Power, Value = 4m }),
            windowStart);

        aggregator.Add(
            CreateMessage(
                "device-1",
                "site-2",
                new Reading { Metric = Metric.Energy, Value = 3m },
                new Reading { Metric = Metric.Temperature, Value = 19m },
                new Reading { Metric = Metric.Power, Value = 6m }),
            windowStart);

        var window = Assert.Single(aggregator.Windows);
        Assert.Equal("site-1", window.SiteId);
        Assert.Equal(2, window.MessageCount);
        Assert.Equal(5m, window.EnergyKwh);
        Assert.Equal(24m, window.MaxTemperatureC);
        Assert.Equal(10m, window.PowerSumKw);
        Assert.Equal(2, window.PowerReadings);
        Assert.Equal(5m, window.AveragePowerKw);
    }

    [Fact]
    public void Add_MessagesWithoutPowerReadings_LeavesAveragePowerNull()
    {
        var aggregator = new DeviceWindowAggregator();
        aggregator.Add(
            CreateMessage(
                "device-1",
                "site-1",
                new Reading { Metric = Metric.Energy, Value = 0m },
                new Reading { Metric = Metric.Temperature, Value = -5m }),
            Utc(2026, 10, 19, 12, 0));
        aggregator.Add(
            CreateMessage("device-1", "site-1"),
            Utc(2026, 10, 19, 12, 0));

        var window = Assert.Single(aggregator.Windows);
        Assert.Equal(2, window.MessageCount);
        Assert.Equal(0m, window.EnergyKwh);
        Assert.Equal(-5m, window.MaxTemperatureC);
        Assert.Equal(0m, window.PowerSumKw);
        Assert.Equal(0, window.PowerReadings);
        Assert.Null(window.AveragePowerKw);
    }

    [Fact]
    public void Add_UnknownMetric_DoesNotChangeAggregates()
    {
        var aggregator = new DeviceWindowAggregator();
        aggregator.Add(
            CreateMessage(
                "device-1",
                "site-1",
                new Reading { Metric = (Metric)99, Value = 10m }),
            Utc(2026, 10, 19, 12, 0));

        var window = Assert.Single(aggregator.Windows);
        Assert.Equal(1, window.MessageCount);
        Assert.Equal(0m, window.EnergyKwh);
        Assert.Null(window.MaxTemperatureC);
        Assert.Equal(0m, window.PowerSumKw);
        Assert.Equal(0, window.PowerReadings);
        Assert.Null(window.AveragePowerKw);
    }

    [Fact]
    public void Add_DifferentDevicesOrWindows_CreatesSeparateAggregates()
    {
        var aggregator = new DeviceWindowAggregator();
        var firstWindow = Utc(2026, 10, 19, 12, 0);
        aggregator.Add(
            CreateMessage("device-1", "site-1", new Reading { Metric = Metric.Energy, Value = 1m }),
            firstWindow);
        aggregator.Add(
            CreateMessage("device-2", "site-1", new Reading { Metric = Metric.Energy, Value = 2m }),
            firstWindow);
        aggregator.Add(
            CreateMessage("device-1", "site-1", new Reading { Metric = Metric.Energy, Value = 3m }),
            firstWindow.AddMinutes(15));

        Assert.Equal(3, aggregator.Windows.Count);
        Assert.Collection(
            aggregator.WindowsFor("device-1"),
            window =>
            {
                Assert.Equal(firstWindow, window.WindowStart);
                Assert.Equal(1m, window.EnergyKwh);
            },
            window =>
            {
                Assert.Equal(firstWindow.AddMinutes(15), window.WindowStart);
                Assert.Equal(3m, window.EnergyKwh);
            });
        Assert.Equal(2m, Assert.Single(aggregator.WindowsFor("device-2")).EnergyKwh);
    }

    [Fact]
    public void Windows_AreOrderedByWindowStartThenDeviceId()
    {
        var aggregator = new DeviceWindowAggregator();
        var laterWindow = Utc(2026, 10, 19, 12, 15);
        var earlierWindow = Utc(2026, 10, 19, 12, 0);
        aggregator.Add(CreateMessage("device-z", "site-1"), laterWindow);
        aggregator.Add(CreateMessage("device-z", "site-1"), earlierWindow);
        aggregator.Add(CreateMessage("device-b", "site-1"), earlierWindow);
        aggregator.Add(CreateMessage("device-a", "site-1"), earlierWindow);

        Assert.Collection(
            aggregator.Windows,
            window =>
            {
                Assert.Equal("device-a", window.DeviceId);
                Assert.Equal(earlierWindow, window.WindowStart);
            },
            window =>
            {
                Assert.Equal("device-b", window.DeviceId);
                Assert.Equal(earlierWindow, window.WindowStart);
            },
            window =>
            {
                Assert.Equal("device-z", window.DeviceId);
                Assert.Equal(earlierWindow, window.WindowStart);
            },
            window =>
            {
                Assert.Equal("device-z", window.DeviceId);
                Assert.Equal(laterWindow, window.WindowStart);
            });
    }

    [Fact]
    public void WindowsFor_NoMatchingDevice_ReturnsEmptyList()
    {
        var aggregator = new DeviceWindowAggregator();
        aggregator.Add(CreateMessage("device-1", "site-1"), Utc(2026, 10, 19, 12, 0));

        Assert.Empty(aggregator.WindowsFor("missing-device"));
    }

    private static TelemetryMessage CreateMessage(string deviceId, string siteId, params Reading[] readings) =>
        new()
        {
            DeviceId = deviceId,
            SiteId = siteId,
            Readings = readings.ToList()
        };

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);
}
