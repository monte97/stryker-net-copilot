using FlussiEnergia.Contracts;
using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Bolletta giornaliera di un sito, divisa per fasce orarie, in ora locale del sito.
public class BillingCalc
{
    private readonly ITariffProvider _tariffs;

    public BillingCalc(ITariffProvider tariffs)
    {
        _tariffs = tariffs;
    }

    // Fasce semplificate: F1 dal lunedì al venerdì dalle 8 alle 19; F2 dal lunedì al venerdì
    // dalle 7 alle 8 e dalle 19 alle 23, il sabato dalle 7 alle 23; F3 tutto il resto,
    // le domeniche e i festivi.
    public static TariffBand BandFor(DateTime local, bool holiday)
    {
        if (holiday || local.DayOfWeek == DayOfWeek.Sunday)
            return TariffBand.F3;

        var h = local.Hour;
        if (local.DayOfWeek == DayOfWeek.Saturday)
            return h >= 7 && h < 23 ? TariffBand.F2 : TariffBand.F3;

        if (h >= 8 && h < 19)
            return TariffBand.F1;
        if (h == 7 || (h >= 19 && h < 23))
            return TariffBand.F2;
        return TariffBand.F3;
    }

    public DailyBill Build(string siteId, DateOnly day, string timeZoneId, IEnumerable<WindowAggregate> windows)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var holiday = _tariffs.IsHoliday(day);

        var rows = windows
            .Where(w => w.SiteId == siteId)
            .Select(w => new { Window = w, Local = TimeZoneInfo.ConvertTime(w.WindowStart, tz).DateTime })
            .Where(x => DateOnly.FromDateTime(x.Local) == day)
            .ToList();

        var byBand = rows
            .GroupBy(x => BandFor(x.Local, holiday))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Window.EnergyKwh));

        var cost = byBand.Sum(kv => kv.Value * _tariffs.PriceFor(siteId, kv.Key));

        return new DailyBill
        {
            SiteId = siteId,
            Day = day,
            EnergyByBand = byBand,
            TotalKwh = Math.Round(byBand.Values.Sum(), 3),
            CostEur = Math.Round(cost, 2, MidpointRounding.AwayFromZero),
            Devices = rows.Select(x => x.Window.DeviceId).Distinct().Count(),
            Windows = rows.Count
        };
    }
}
