using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class DailyJobTests
{
    [Fact]
    public void Run_FiltersBySiteOrdersEachDeviceAndSortsAnomalies()
    {
        var job = CreateJob(new TestDeviceRegistry(), Rules());
        var day = new DateOnly(2026, 3, 2);
        var windows = new[]
        {
            Window("site-a", "device-z", "2026-03-02T11:00:00Z", 0m, temperature: 11m),
            Window("site-a", "device-a", "2026-03-02T10:15:00Z", 10m, temperature: 11m),
            Window("site-a", "device-a", "2026-03-02T10:00:00Z", 1m, temperature: 11m),
            Window("site-a", "device-b", "2026-03-02T10:00:00Z", 0m, temperature: 11m),
            Window("other-site", "device-other", "2026-03-02T09:00:00Z", 100m, temperature: 100m)
        };

        var result = job.Run("site-a", day, windows);

        Assert.Equal("site-a", result.Bill.SiteId);
        Assert.Equal(day, result.Bill.Day);
        Assert.Equal(4, result.Bill.Windows);
        Assert.Equal(3, result.Bill.Devices);
        Assert.Equal(11m, result.Bill.TotalKwh);
        Assert.Collection(
            result.Anomalies,
            anomaly => AssertAnomaly(anomaly, "device-a", "2026-03-02T10:00:00Z", AnomalyKind.Overheating),
            anomaly => AssertAnomaly(anomaly, "device-b", "2026-03-02T10:00:00Z", AnomalyKind.Overheating),
            anomaly => AssertAnomaly(anomaly, "device-a", "2026-03-02T10:15:00Z", AnomalyKind.Overheating),
            anomaly => AssertAnomaly(anomaly, "device-a", "2026-03-02T10:15:00Z", AnomalyKind.EnergySpike),
            anomaly => AssertAnomaly(anomaly, "device-z", "2026-03-02T11:00:00Z", AnomalyKind.Overheating));
    }

    [Fact]
    public void Run_UsesFirstKnownNonEmptyDeviceTimezoneForTheBill()
    {
        var registry = new TestDeviceRegistry(
            ("device-empty", string.Empty),
            ("device-la", "America/Los_Angeles"));
        var job = CreateJob(registry, Rules());
        var windows = new[]
        {
            Window("site-a", "device-unknown", "2026-03-02T08:30:00Z", 1m),
            Window("site-a", "device-empty", "2026-03-02T08:30:00Z", 2m),
            Window("site-a", "device-la", "2026-03-02T01:00:00Z", 3m)
        };

        var result = job.Run("site-a", new DateOnly(2026, 3, 1), windows);

        Assert.Equal(1, result.Bill.Windows);
        Assert.Equal(1, result.Bill.Devices);
        Assert.Equal(3m, result.Bill.TotalKwh);
        Assert.Empty(result.Anomalies);
    }

    [Fact]
    public void Run_BillsAllWindowsOnThe25HourDayInTheDeviceTimezone()
    {
        var registry = new TestDeviceRegistry(("device-a", "Europe/Rome"));
        var job = CreateJob(registry, Rules());
        var day = new DateOnly(2026, 10, 25);
        var utcDayStart = DateTimeOffset.Parse("2026-10-24T22:00:00Z");
        var windows = Enumerable.Range(0, 100)
            .Select(index => Window(
                "site-a",
                "device-a",
                utcDayStart.AddMinutes(index * 15).ToString("O"),
                0.25m))
            .ToArray();

        var result = job.Run("site-a", day, windows);

        Assert.Equal(100, result.Bill.Windows);
        Assert.Equal(1, result.Bill.Devices);
        Assert.Equal(25m, result.Bill.TotalKwh);
        Assert.Equal(
            new Dictionary<TariffBand, decimal> { [TariffBand.F3] = 25m },
            result.Bill.EnergyByBand);
        Assert.Empty(result.Anomalies);
    }

    [Fact]
    public void Run_FallsBackToUtcWhenNoSiteDeviceHasAKnownTimezone()
    {
        var registry = new TestDeviceRegistry(("device-empty", string.Empty));
        var job = CreateJob(registry, Rules());
        var windows = new[]
        {
            Window("site-a", "device-unknown", "2026-03-02T01:00:00Z", 1m),
            Window("site-a", "device-empty", "2026-03-02T02:00:00Z", 2m),
            Window("other-site", "device-la", "2026-03-02T01:00:00Z", 100m)
        };

        var result = job.Run("site-a", new DateOnly(2026, 3, 2), windows);

        Assert.Equal(2, result.Bill.Windows);
        Assert.Equal(2, result.Bill.Devices);
        Assert.Equal(3m, result.Bill.TotalKwh);
        Assert.Empty(result.Anomalies);
    }

    [Fact]
    public void Run_ReturnsEmptyBillAndAnomaliesWhenSiteHasNoWindows()
    {
        var job = CreateJob(new TestDeviceRegistry(), Rules());
        var day = new DateOnly(2026, 3, 2);

        var result = job.Run(
            "site-a",
            day,
            new[] { Window("other-site", "device-a", "2026-03-02T08:00:00Z", 10m, temperature: 100m) });

        Assert.Equal("site-a", result.Bill.SiteId);
        Assert.Equal(day, result.Bill.Day);
        Assert.Empty(result.Bill.EnergyByBand);
        Assert.Equal(0m, result.Bill.TotalKwh);
        Assert.Equal(0, result.Bill.Windows);
        Assert.Empty(result.Anomalies);
    }

    private static DailyJob CreateJob(IDeviceRegistry registry, DeviceRules rules) =>
        new(registry, new BillingCalc(new TestTariffProvider()), rules);

    private static DeviceRules Rules() =>
        new(new Dictionary<DeviceType, RuleSet>
        {
            [DeviceType.Meter] = new()
            {
                MaxTempC = 10m,
                MaxPowerKw = decimal.MaxValue,
                MinVoltageV = decimal.MinValue,
                SpikeFactor = 2m,
                BaselineWindows = 1,
                MaxGapWindows = int.MaxValue
            }
        });

    private static WindowAggregate Window(
        string siteId,
        string deviceId,
        string start,
        decimal energy,
        decimal? temperature = null) =>
        new()
        {
            SiteId = siteId,
            DeviceId = deviceId,
            DeviceType = DeviceType.Meter,
            WindowStart = DateTimeOffset.Parse(start),
            EnergyKwh = energy,
            MaxTempC = temperature
        };

    private static void AssertAnomaly(
        Anomaly anomaly,
        string deviceId,
        string windowStart,
        AnomalyKind kind)
    {
        Assert.Equal(deviceId, anomaly.DeviceId);
        Assert.Equal(DateTimeOffset.Parse(windowStart), anomaly.WindowStart);
        Assert.Equal(kind, anomaly.Kind);
    }

    private sealed class TestDeviceRegistry(params (string DeviceId, string TimeZoneId)[] devices) : IDeviceRegistry
    {
        private readonly Dictionary<string, DeviceInfo> _devices = devices.ToDictionary(
            device => device.DeviceId,
            device => new DeviceInfo
            {
                DeviceId = device.DeviceId,
                SiteId = "site-a",
                TimeZoneId = device.TimeZoneId
            });

        public DeviceInfo? Find(string deviceId) => _devices.GetValueOrDefault(deviceId);
    }

    private sealed class TestTariffProvider : ITariffProvider
    {
        public decimal PriceFor(string siteId, TariffBand band) => 0m;

        public bool IsHoliday(DateOnly day) => false;
    }
}
