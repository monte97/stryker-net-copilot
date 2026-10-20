using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class DeviceRulesTests
{
    [Fact]
    public void Defaults_ContainsRulesForEveryDeviceType()
    {
        var rules = new DeviceRules();

        Assert.Equal(
            new[] { DeviceType.Meter, DeviceType.Inverter, DeviceType.Hvac },
            DeviceRules.Defaults.Keys.OrderBy(type => type));
        AssertRule(DeviceType.Meter, 70m, 50m, 207m, 3m, 4, 2);
        AssertRule(DeviceType.Inverter, 85m, 100m, 200m, 2.5m, 8, 1);
        AssertRule(DeviceType.Hvac, 60m, 30m, 207m, 4m, 4, 4);

        void AssertRule(
            DeviceType type,
            decimal maxTemp,
            decimal maxPower,
            decimal minVoltage,
            decimal spikeFactor,
            int baselineWindows,
            int maxGapWindows)
        {
            var window = Window();
            window.MaxTempC = maxTemp + 1m;
            window.PowerSumKw = maxPower + 1m;
            window.PowerCount = 1;
            window.MinVoltageV = minVoltage - 1m;

            var anomalies = rules.Check(type, new[] { window });

            Assert.Equal(
                new[] { AnomalyKind.Overheating, AnomalyKind.Overpower, AnomalyKind.Undervoltage },
                anomalies.Select(anomaly => anomaly.Kind));
            Assert.Equal(spikeFactor, DeviceRules.Defaults[type].SpikeFactor);
            Assert.Equal(baselineWindows, DeviceRules.Defaults[type].BaselineWindows);
            Assert.Equal(maxGapWindows, DeviceRules.Defaults[type].MaxGapWindows);
        }
    }

    [Fact]
    public void Check_ReturnsNoAnomaliesForUnconfiguredDeviceType()
    {
        var rules = new DeviceRules(new Dictionary<DeviceType, RuleSet>());

        Assert.Empty(rules.Check(DeviceType.Meter, new[] { Window() }));
    }

    [Fact]
    public void Check_UsesCustomRulesAndReportsValuesBeyondStrictThresholds()
    {
        var rules = new DeviceRules(new Dictionary<DeviceType, RuleSet>
        {
            [DeviceType.Meter] = new RuleSet
            {
                MaxTempC = 10m,
                MaxPowerKw = 20m,
                MinVoltageV = 90m,
                BaselineWindows = 10,
                MaxGapWindows = 10
            }
        });
        var atThreshold = Window("device-boundary");
        atThreshold.MaxTempC = 10m;
        atThreshold.PowerSumKw = 20m;
        atThreshold.PowerCount = 1;
        atThreshold.MinVoltageV = 90m;
        var aboveThreshold = Window("device-alert");
        aboveThreshold.MaxTempC = 10.1m;
        aboveThreshold.PowerSumKw = 20.001m;
        aboveThreshold.PowerCount = 1;
        aboveThreshold.MinVoltageV = 89.9m;

        var anomalies = rules.Check(DeviceType.Meter, new[] { atThreshold, aboveThreshold });

        Assert.Collection(
            anomalies,
            overheating => AssertAnomaly(overheating, aboveThreshold, AnomalyKind.Overheating, $"temperatura {10.1m} C oltre {10m}"),
            overpower => AssertAnomaly(overpower, aboveThreshold, AnomalyKind.Overpower, $"potenza media {20.001m:0.###} kW oltre {20m}"),
            undervoltage => AssertAnomaly(undervoltage, aboveThreshold, AnomalyKind.Undervoltage, $"tensione minima {89.9m} V sotto {90m}"));
    }

    [Fact]
    public void Check_SkipsMissingMeasurementsAndDoesNotFlagThresholdValues()
    {
        var rules = Rules(maxTemp: 10m, maxPower: 20m, minVoltage: 90m);
        var window = Window();
        window.MaxTempC = 10m;
        window.PowerSumKw = 100m;
        window.PowerCount = 0;
        window.MinVoltageV = 90m;

        Assert.Empty(rules.Check(DeviceType.Meter, new[] { window }));

        window.MaxTempC = null;
        window.MinVoltageV = null;
        Assert.Empty(rules.Check(DeviceType.Meter, new[] { window }));
    }

    [Fact]
    public void Check_ReportsEnergySpikeOnlyWhenItExceedsAverageOfPreviousBaselineWindows()
    {
        var rules = Rules(spikeFactor: 2m, baselineWindows: 2);
        var windows = new[]
        {
            Window(energy: 2m),
            Window(energy: 4m),
            Window(energy: 6m),
            Window(energy: 10m),
            Window(energy: 16.1m)
        };

        var anomaly = Assert.Single(rules.Check(DeviceType.Meter, windows));

        AssertAnomaly(
            anomaly,
            windows[4],
            AnomalyKind.EnergySpike,
            $"energia {16.1m} kWh contro una media di {8m:0.###}");
    }

    [Fact]
    public void Check_DoesNotReportSpikeBeforeBaselineIsAvailableOrWhenBaselineIsNotPositive()
    {
        var rules = Rules(spikeFactor: 2m, baselineWindows: 2);

        Assert.Empty(rules.Check(DeviceType.Meter, new[]
        {
            Window(energy: 100m),
            Window(energy: 0m),
            Window(energy: 100m)
        }));
        Assert.Empty(rules.Check(DeviceType.Meter, new[]
        {
            Window(energy: -2m),
            Window(energy: -1m),
            Window(energy: 100m)
        }));
    }

    [Fact]
    public void Check_DoesNotReportSpikeWhenAvailableBaselineIsZero()
    {
        var rules = Rules(spikeFactor: 2m, baselineWindows: 2);

        Assert.Empty(rules.Check(DeviceType.Meter, new[]
        {
            Window(energy: 0m),
            Window(energy: 0m),
            Window(energy: 10m)
        }));
    }

    [Fact]
    public void Check_ReportsDataGapOnlyWhenMissingWindowsExceedConfiguredLimit()
    {
        var rules = Rules(maxGapWindows: 1);
        var windows = new[]
        {
            Window(time: "2026-03-01T10:00:00Z"),
            Window(time: "2026-03-01T10:30:00Z"),
            Window(time: "2026-03-01T11:30:00Z")
        };

        var anomaly = Assert.Single(rules.Check(DeviceType.Meter, windows));

        AssertAnomaly(
            anomaly,
            windows[2],
            AnomalyKind.DataGap,
            "3 finestre senza dati");
    }

    [Fact]
    public void Check_PreservesWindowIdentityAndReportsEveryApplicableKind()
    {
        var rules = Rules(
            maxTemp: 10m,
            maxPower: 20m,
            minVoltage: 90m,
            spikeFactor: 2m,
            baselineWindows: 1,
            maxGapWindows: 0);
        var previous = Window("device-1", "2026-03-01T10:00:00Z", 1m);
        var current = Window("device-2", "2026-03-01T10:30:00Z", 3m);
        current.MaxTempC = 11m;
        current.PowerSumKw = 21m;
        current.PowerCount = 1;
        current.MinVoltageV = 89m;

        var anomalies = rules.Check(DeviceType.Meter, new[] { previous, current });

        Assert.Equal(
            new[]
            {
                AnomalyKind.Overheating,
                AnomalyKind.Overpower,
                AnomalyKind.Undervoltage,
                AnomalyKind.EnergySpike,
                AnomalyKind.DataGap
            },
            anomalies.Select(anomaly => anomaly.Kind));
        Assert.All(anomalies, anomaly =>
        {
            Assert.Equal(current.DeviceId, anomaly.DeviceId);
            Assert.Equal(current.WindowStart, anomaly.WindowStart);
            Assert.False(string.IsNullOrEmpty(anomaly.Detail));
        });
    }

    private static DeviceRules Rules(
        decimal maxTemp = decimal.MaxValue,
        decimal maxPower = decimal.MaxValue,
        decimal minVoltage = decimal.MinValue,
        decimal spikeFactor = decimal.MaxValue,
        int baselineWindows = int.MaxValue,
        int maxGapWindows = int.MaxValue) =>
        new(new Dictionary<DeviceType, RuleSet>
        {
            [DeviceType.Meter] = new RuleSet
            {
                MaxTempC = maxTemp,
                MaxPowerKw = maxPower,
                MinVoltageV = minVoltage,
                SpikeFactor = spikeFactor,
                BaselineWindows = baselineWindows,
                MaxGapWindows = maxGapWindows
            }
        });

    private static WindowAggregate Window(
        string deviceId = "device-1",
        string time = "2026-03-01T10:00:00Z",
        decimal energy = 0m) =>
        new()
        {
            DeviceId = deviceId,
            WindowStart = DateTimeOffset.Parse(time),
            EnergyKwh = energy
        };

    private static void AssertAnomaly(
        Anomaly anomaly,
        WindowAggregate window,
        AnomalyKind kind,
        string detail)
    {
        Assert.Equal(window.DeviceId, anomaly.DeviceId);
        Assert.Equal(window.WindowStart, anomaly.WindowStart);
        Assert.Equal(kind, anomaly.Kind);
        Assert.Equal(detail, anomaly.Detail);
    }
}
