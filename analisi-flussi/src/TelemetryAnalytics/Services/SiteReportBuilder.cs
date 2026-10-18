using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

// Report giornaliero per sito, usato dalla fatturazione. Tariffa a fasce: F1 nei giorni
// feriali dalle 8 alle 19 (ora locale del sito), F2 nel resto del tempo.
public class SiteReportBuilder
{
    public const decimal PeakTariffEurPerKwh = 0.32m;
    public const decimal OffPeakTariffEurPerKwh = 0.21m;

    private readonly TimeZoneInfo _siteTimeZone;

    public SiteReportBuilder(TimeZoneInfo siteTimeZone)
    {
        _siteTimeZone = siteTimeZone;
    }

    public SiteReport Build(string siteId, DateOnly day, IEnumerable<DeviceWindow> windows)
    {
        var dayWindows = windows
            .Where(w => w.SiteId == siteId)
            .Where(w => DateOnly.FromDateTime(ToLocal(w.WindowStart)) == day)
            .ToList();

        var cost = dayWindows.Sum(w => w.EnergyKwh * TariffFor(w.WindowStart));

        return new SiteReport
        {
            SiteId = siteId,
            Day = day,
            EnergyKwh = Math.Round(dayWindows.Sum(w => w.EnergyKwh), 3),
            CostEur = Math.Round(cost, 2, MidpointRounding.AwayFromZero),
            PeakAveragePowerKw = dayWindows
                .Where(w => w.AveragePowerKw.HasValue)
                .Select(w => w.AveragePowerKw!.Value)
                .DefaultIfEmpty(0m)
                .Max(),
            DevicesReporting = dayWindows.Select(w => w.DeviceId).Distinct().Count()
        };
    }

    public decimal TariffFor(DateTimeOffset windowStart)
    {
        var local = ToLocal(windowStart);
        var weekday = local.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        var peakHours = local.Hour >= 8 && local.Hour < 19;
        return weekday && peakHours ? PeakTariffEurPerKwh : OffPeakTariffEurPerKwh;
    }

    private DateTime ToLocal(DateTimeOffset instant) =>
        TimeZoneInfo.ConvertTime(instant, _siteTimeZone).DateTime;
}
