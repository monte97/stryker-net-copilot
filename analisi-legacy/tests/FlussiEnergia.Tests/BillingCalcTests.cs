using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class BillingCalcTests
{
    public static TheoryData<DateTime, bool, TariffBand> BandCases => new()
    {
        { new DateTime(2026, 3, 2, 6, 59, 0), false, TariffBand.F3 },
        { new DateTime(2026, 3, 2, 7, 0, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 2, 7, 59, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 2, 8, 0, 0), false, TariffBand.F1 },
        { new DateTime(2026, 3, 2, 18, 59, 0), false, TariffBand.F1 },
        { new DateTime(2026, 3, 2, 19, 0, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 2, 22, 59, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 2, 23, 0, 0), false, TariffBand.F3 },
        { new DateTime(2026, 3, 7, 6, 59, 0), false, TariffBand.F3 },
        { new DateTime(2026, 3, 7, 7, 0, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 7, 22, 59, 0), false, TariffBand.F2 },
        { new DateTime(2026, 3, 7, 23, 0, 0), false, TariffBand.F3 },
        { new DateTime(2026, 3, 8, 12, 0, 0), false, TariffBand.F3 },
        { new DateTime(2026, 3, 2, 12, 0, 0), true, TariffBand.F3 },
        { new DateTime(2026, 3, 7, 12, 0, 0), true, TariffBand.F3 }
    };

    [Theory]
    [MemberData(nameof(BandCases))]
    public void BandFor_ReturnsExpectedBandAtDayAndHourBoundaries(
        DateTime local,
        bool holiday,
        TariffBand expected)
    {
        Assert.Equal(expected, BillingCalc.BandFor(local, holiday));
    }

    [Fact]
    public void Build_FiltersRowsAndAggregatesEnergyCostAndCountsByBand()
    {
        var tariffs = new TestTariffProvider(
            prices: new Dictionary<TariffBand, decimal>
            {
                [TariffBand.F1] = 2m,
                [TariffBand.F2] = 1m,
                [TariffBand.F3] = 3m
            });
        var calc = new BillingCalc(tariffs);
        var day = new DateOnly(2026, 3, 2);
        var windows = new[]
        {
            Window("site-a", "device-a", "2026-03-02T07:00:00Z", 0.125m),
            Window("site-a", "device-a", "2026-03-02T08:00:00Z", 0.250m),
            Window("site-a", "device-b", "2026-03-02T19:00:00Z", 0.375m),
            Window("site-a", "device-b", "2026-03-02T18:59:00Z", 0.125m),
            Window("site-a", "device-c", "2026-03-01T23:30:00-01:00", 0.200m),
            Window("other-site", "device-x", "2026-03-02T08:00:00Z", 50m),
            Window("site-a", "device-d", "2026-03-03T08:00:00Z", 50m)
        };

        var bill = calc.Build("site-a", day, "UTC", windows);

        Assert.Equal("site-a", bill.SiteId);
        Assert.Equal(day, bill.Day);
        Assert.Equal(
            new Dictionary<TariffBand, decimal>
            {
                [TariffBand.F1] = 0.375m,
                [TariffBand.F2] = 0.5m,
                [TariffBand.F3] = 0.2m
            },
            bill.EnergyByBand);
        Assert.Equal(1.075m, bill.TotalKwh);
        Assert.Equal(1.85m, bill.CostEur);
        Assert.Equal(3, bill.Devices);
        Assert.Equal(5, bill.Windows);
        Assert.Equal(new[] { day }, tariffs.HolidayDays);
        Assert.Equal(
            new[] { TariffBand.F1, TariffBand.F2, TariffBand.F3 },
            tariffs.RequestedPrices.OrderBy(band => band));
    }

    [Fact]
    public void Build_TreatsEveryWindowAsF3OnHoliday()
    {
        var tariffs = new TestTariffProvider(
            isHoliday: true,
            prices: new Dictionary<TariffBand, decimal>
            {
                [TariffBand.F1] = 0m,
                [TariffBand.F2] = 0.5m,
                [TariffBand.F3] = 1m
            });
        var calc = new BillingCalc(tariffs);
        var day = new DateOnly(2026, 3, 2);
        var windows = new[]
        {
            Window("site-a", "device-a", "2026-03-02T10:00:00Z", 1.2345m),
            Window("site-a", "device-b", "2026-03-02T20:00:00Z", 2.01m)
        };

        var bill = calc.Build("site-a", day, "UTC", windows);

        Assert.Equal(new Dictionary<TariffBand, decimal> { [TariffBand.F3] = 3.2445m }, bill.EnergyByBand);
        Assert.Equal(3.244m, bill.TotalKwh);
        Assert.Equal(3.24m, bill.CostEur);
        Assert.Equal(new[] { TariffBand.F3 }, tariffs.RequestedPrices);
    }

    [Fact]
    public void Build_RoundsTotalKwhToThreePlacesAndCurrencyAwayFromZero()
    {
        var tariffs = new TestTariffProvider(
            prices: new Dictionary<TariffBand, decimal>
            {
                [TariffBand.F1] = 0m,
                [TariffBand.F2] = 0.5m
            });
        var calc = new BillingCalc(tariffs);
        var day = new DateOnly(2026, 3, 2);

        var bill = calc.Build(
            "site-a",
            day,
            "UTC",
            new[]
            {
                Window("site-a", "device-a", "2026-03-02T08:00:00Z", 1.2345m),
                Window("site-a", "device-b", "2026-03-02T07:00:00Z", 2.01m)
            });

        Assert.Equal(3.244m, bill.TotalKwh);
        Assert.Equal(1.01m, bill.CostEur);
    }

    [Theory]
    [InlineData("2026-03-29T01:30:00Z", "2026-03-29T03:30:00")]
    [InlineData("2026-10-25T01:30:00Z", "2026-10-25T02:30:00")]
    public void Build_UsesItalyLocalTimeAcrossDstTransitions(
        string utcStart,
        string localStart)
    {
        var tariffs = new TestTariffProvider(
            prices: new Dictionary<TariffBand, decimal>
            {
                [TariffBand.F1] = 1m,
                [TariffBand.F2] = 2m,
                [TariffBand.F3] = 3m
            });
        var calc = new BillingCalc(tariffs);
        var utc = DateTimeOffset.Parse(utcStart);
        var local = TimeZoneInfo.ConvertTime(
            utc,
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome"));

        var bill = calc.Build(
            "site-a",
            DateOnly.FromDateTime(local.DateTime),
            "Europe/Rome",
            new[] { Window("site-a", "device-a", utcStart, 1m) });

        Assert.Equal(DateTime.Parse(localStart), local.DateTime);
        Assert.Equal(1m, bill.TotalKwh);
        Assert.Equal(1, bill.Windows);
    }

    [Fact]
    public void Build_ReturnsEmptyBillAndDoesNotRequestPricesWhenNoRowsMatch()
    {
        var tariffs = new TestTariffProvider();
        var calc = new BillingCalc(tariffs);

        var bill = calc.Build(
            "site-a",
            new DateOnly(2026, 3, 2),
            "UTC",
            new[]
            {
                Window("other-site", "device-a", "2026-03-02T08:00:00Z", 1m),
                Window("site-a", "device-b", "2026-03-03T08:00:00Z", 2m)
            });

        Assert.Empty(bill.EnergyByBand);
        Assert.Equal(0m, bill.TotalKwh);
        Assert.Equal(0m, bill.CostEur);
        Assert.Equal(0, bill.Devices);
        Assert.Equal(0, bill.Windows);
        Assert.Empty(tariffs.RequestedPrices);
        Assert.Equal(new[] { new DateOnly(2026, 3, 2) }, tariffs.HolidayDays);
    }

    private static WindowAggregate Window(
        string siteId,
        string deviceId,
        string start,
        decimal energyKwh) =>
        new()
        {
            SiteId = siteId,
            DeviceId = deviceId,
            WindowStart = DateTimeOffset.Parse(start),
            EnergyKwh = energyKwh
        };

    private sealed class TestTariffProvider(
        bool isHoliday = false,
        Dictionary<TariffBand, decimal>? prices = null) : ITariffProvider
    {
        private readonly Dictionary<TariffBand, decimal> _prices = prices ?? new();

        public List<DateOnly> HolidayDays { get; } = [];

        public List<TariffBand> RequestedPrices { get; } = [];

        public decimal PriceFor(string siteId, TariffBand band)
        {
            RequestedPrices.Add(band);
            return _prices.GetValueOrDefault(band);
        }

        public bool IsHoliday(DateOnly day)
        {
            HolidayDays.Add(day);
            return isHoliday;
        }
    }
}
