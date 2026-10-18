using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class AnomalyDetectorTests
{
    private static readonly DateTimeOffset WindowStart =
        new(2026, 10, 19, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Detect_EmptyWindows_ReturnsNoAnomalies()
    {
        var anomalies = new AnomalyDetector().Detect(Array.Empty<DeviceWindow>());

        Assert.Empty(anomalies);
    }

    [Fact]
    public void Detect_ReadingsAtThresholds_ReturnsNoAnomalies()
    {
        var windows = new[]
        {
            CreateWindow(temperature: AnomalyDetector.OverheatingThresholdC),
            CreateWindow(temperature: 20m, energy: 1m, power: 1m),
            CreateWindow(temperature: 20m, energy: 1m, power: 1m),
            CreateWindow(temperature: 20m, energy: 1m, power: 1m),
            CreateWindow(temperature: 20m, energy: AnomalyDetector.SpikeFactor, power: 1m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        Assert.Empty(anomalies);
    }

    [Fact]
    public void Detect_TemperatureAboveThreshold_ReturnsOverheatingWithWindowMetadata()
    {
        var window = CreateWindow(
            deviceId: "device-hot",
            temperature: AnomalyDetector.OverheatingThresholdC + 0.01m);

        var anomalies = new AnomalyDetector().Detect(new[] { window });

        var anomaly = Assert.Single(anomalies);
        Assert.Equal(AnomalyType.Overheating, anomaly.Type);
        Assert.Equal("device-hot", anomaly.DeviceId);
        Assert.Equal(window.WindowStart, anomaly.WindowStart);
        Assert.Equal(
            $"Temperatura massima {AnomalyDetector.OverheatingThresholdC + 0.01m} C",
            anomaly.Detail);
    }

    [Fact]
    public void Detect_FewerThanFourPreviousWindows_DoesNotEvaluateEnergySpike()
    {
        var windows = new[]
        {
            CreateWindow(energy: 1m),
            CreateWindow(energy: 1m),
            CreateWindow(energy: 1m),
            CreateWindow(energy: 4m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        Assert.Empty(anomalies);
    }

    [Fact]
    public void Detect_EnergyAboveThreeTimesFourWindowBaseline_ReturnsEnergySpike()
    {
        var windows = new[]
        {
            CreateWindow(energy: 1m),
            CreateWindow(energy: 2m),
            CreateWindow(energy: 3m),
            CreateWindow(energy: 2m),
            CreateWindow(deviceId: "device-spike", energy: 7m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        var anomaly = Assert.Single(anomalies);
        Assert.Equal(AnomalyType.EnergySpike, anomaly.Type);
        Assert.Equal("device-spike", anomaly.DeviceId);
        Assert.Equal(windows[4].WindowStart, anomaly.WindowStart);
        Assert.Equal("Energia 7 kWh contro una media di 2", anomaly.Detail);
    }

    [Fact]
    public void Detect_ZeroBaseline_DoesNotReportEnergySpike()
    {
        var windows = new[]
        {
            CreateWindow(energy: 0m),
            CreateWindow(energy: 0m),
            CreateWindow(energy: 0m),
            CreateWindow(energy: 0m),
            CreateWindow(energy: 100m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        Assert.Empty(anomalies);
    }

    [Fact]
    public void Detect_TwoConsecutiveZeroPowerWindows_ReportsPowerLossOnlyOnce()
    {
        var windows = new[]
        {
            CreateWindow(power: 0m),
            CreateWindow(power: 0m),
            CreateWindow(power: 0m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        var anomaly = Assert.Single(anomalies);
        Assert.Equal(AnomalyType.PowerLoss, anomaly.Type);
        Assert.Equal(windows[1].DeviceId, anomaly.DeviceId);
        Assert.Equal(windows[1].WindowStart, anomaly.WindowStart);
        Assert.Equal("Potenza a zero da 2 finestre", anomaly.Detail);
    }

    [Fact]
    public void Detect_PowerLossRunAfterNonzeroPower_ReportsAtThresholdWindow()
    {
        var windows = new[]
        {
            CreateWindow(power: 0m),
            CreateWindow(power: 1m),
            CreateWindow(power: 0m),
            CreateWindow(power: 0m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        var anomaly = Assert.Single(anomalies);
        Assert.Equal(AnomalyType.PowerLoss, anomaly.Type);
        Assert.Equal(windows[3].WindowStart, anomaly.WindowStart);
    }

    [Fact]
    public void Detect_MissingPowerReadings_DoesNotTreatPowerAsZero()
    {
        var windows = new[]
        {
            CreateWindow(power: 0m),
            new DeviceWindow { DeviceId = "device-1", WindowStart = WindowStart.AddMinutes(15) }
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        Assert.Empty(anomalies);
    }

    [Fact]
    public void Detect_MultipleAnomalies_ReturnsEachTypeAtItsTriggeringWindow()
    {
        var windows = new[]
        {
            CreateWindow(energy: 1m, power: 0m),
            CreateWindow(energy: 1m, power: 0m),
            CreateWindow(energy: 1m),
            CreateWindow(energy: 1m),
            CreateWindow(
                deviceId: "device-1",
                temperature: 90m,
                energy: 10m,
                power: 0m)
        };

        var anomalies = new AnomalyDetector().Detect(windows);

        Assert.Collection(
            anomalies,
            powerLoss =>
            {
                Assert.Equal(AnomalyType.PowerLoss, powerLoss.Type);
                Assert.Equal(windows[1].WindowStart, powerLoss.WindowStart);
            },
            overheating =>
            {
                Assert.Equal(AnomalyType.Overheating, overheating.Type);
                Assert.Equal(windows[4].WindowStart, overheating.WindowStart);
            },
            spike =>
            {
                Assert.Equal(AnomalyType.EnergySpike, spike.Type);
                Assert.Equal(windows[4].WindowStart, spike.WindowStart);
            });
    }

    private static DeviceWindow CreateWindow(
        string deviceId = "device-1",
        decimal temperature = 20m,
        decimal energy = 1m,
        decimal? power = 1m,
        int index = 0) =>
        new()
        {
            DeviceId = deviceId,
            WindowStart = WindowStart.AddMinutes(index * 15),
            MaxTemperatureC = temperature,
            EnergyKwh = energy,
            PowerReadings = power.HasValue ? 1 : 0,
            PowerSumKw = power ?? 0m
        };
}
