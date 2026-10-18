using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class SiteReportBuilderTests
{
    private static readonly TimeZoneInfo UtcPlusTwo = TimeZoneInfo.CreateCustomTimeZone(
        "UTC+02",
        TimeSpan.FromHours(2),
        "UTC+02",
        "UTC+02");

    [Theory]
    [InlineData(2026, 10, 19, 8, 0, 0.32)]
    [InlineData(2026, 10, 19, 18, 59, 0.32)]
    [InlineData(2026, 10, 19, 7, 59, 0.21)]
    [InlineData(2026, 10, 19, 19, 0, 0.21)]
    [InlineData(2026, 10, 17, 12, 0, 0.21)]
    [InlineData(2026, 10, 18, 12, 0, 0.21)]
    public void TariffFor_UsesWeekdayAndLocalPeakHours(
        int year,
        int month,
        int day,
        int hour,
        int minute,
        decimal expectedTariff)
    {
        var builder = new SiteReportBuilder(TimeZoneInfo.Utc);
        var windowStart = new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero);

        var tariff = builder.TariffFor(windowStart);

        Assert.Equal(expectedTariff, tariff);
    }

    [Theory]
    [InlineData(6, 0.32)]
    [InlineData(17, 0.21)]
    public void TariffFor_UsesSiteLocalTime(int utcHour, decimal expectedTariff)
    {
        var builder = new SiteReportBuilder(UtcPlusTwo);
        var windowStart = new DateTimeOffset(2026, 10, 19, utcHour, 0, 0, TimeSpan.Zero);

        var tariff = builder.TariffFor(windowStart);

        Assert.Equal(expectedTariff, tariff);
    }

    [Fact]
    public void Build_UsesSiteAndLocalDayAndAggregatesReportValues()
    {
        var builder = new SiteReportBuilder(UtcPlusTwo);
        var day = new DateOnly(2026, 10, 19);
        var windows = new[]
        {
            Window("site-1", "device-1", Utc(2026, 10, 19, 6, 0), 0.015625m, 10m),
            Window("site-1", "device-1", Utc(2026, 10, 18, 22, 30), 1.23456m, null),
            Window("site-1", "device-2", Utc(2026, 10, 19, 17, 0), 0.1004m, 15.5m),
            Window("site-2", "device-3", Utc(2026, 10, 19, 6, 0), 50m, 100m),
            Window("site-1", "device-4", Utc(2026, 10, 19, 22, 30), 50m, 100m),
            Window("site-1", "device-5", Utc(2026, 10, 18, 20, 0), 50m, 100m)
        };

        var report = builder.Build("site-1", day, windows);

        Assert.Equal("site-1", report.SiteId);
        Assert.Equal(day, report.Day);
        Assert.Equal(1.351m, report.EnergyKwh);
        Assert.Equal(0.29m, report.CostEur);
        Assert.Equal(15.5m, report.PeakAveragePowerKw);
        Assert.Equal(2, report.DevicesReporting);
    }

    [Fact]
    public void Build_WhenNoWindowsMatch_ReturnsZeroTotals()
    {
        var builder = new SiteReportBuilder(TimeZoneInfo.Utc);

        var report = builder.Build("site-1", new DateOnly(2026, 10, 19), Array.Empty<DeviceWindow>());

        Assert.Equal("site-1", report.SiteId);
        Assert.Equal(new DateOnly(2026, 10, 19), report.Day);
        Assert.Equal(0m, report.EnergyKwh);
        Assert.Equal(0m, report.CostEur);
        Assert.Equal(0m, report.PeakAveragePowerKw);
        Assert.Equal(0, report.DevicesReporting);
    }

    [Fact]
    public void Build_RoundsCostMidpointAwayFromZero()
    {
        var builder = new SiteReportBuilder(TimeZoneInfo.Utc);
        var window = Window("site-1", "device-1", Utc(2026, 10, 19, 8, 0), 0.015625m);

        var report = builder.Build("site-1", new DateOnly(2026, 10, 19), new[] { window });

        Assert.Equal(0.016m, report.EnergyKwh);
        Assert.Equal(0.01m, report.CostEur);
    }

    private static DeviceWindow Window(
        string siteId,
        string deviceId,
        DateTimeOffset windowStart,
        decimal energyKwh,
        decimal? averagePowerKw = null) =>
        new()
        {
            SiteId = siteId,
            DeviceId = deviceId,
            WindowStart = windowStart,
            EnergyKwh = energyKwh,
            PowerSumKw = averagePowerKw ?? 0m,
            PowerReadings = averagePowerKw.HasValue ? 1 : 0
        };

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);
}
