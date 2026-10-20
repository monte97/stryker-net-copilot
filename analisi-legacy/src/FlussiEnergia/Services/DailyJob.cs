using FlussiEnergia.Contracts;
using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Job notturno: per ogni sito, bolletta del giorno e anomalie dei dispositivi.
public class DailyJob
{
    private readonly IDeviceRegistry _registry;
    private readonly BillingCalc _billing;
    private readonly DeviceRules _rules;

    public DailyJob(IDeviceRegistry registry, BillingCalc billing, DeviceRules rules)
    {
        _registry = registry;
        _billing = billing;
        _rules = rules;
    }

    public DailyResult Run(string siteId, DateOnly day, IReadOnlyList<WindowAggregate> windows)
    {
        var siteWindows = windows.Where(w => w.SiteId == siteId).ToList();

        // Il fuso del sito è quello dei suoi dispositivi; se l'anagrafica non ne conosce nessuno, UTC.
        var tz = siteWindows
            .Select(w => _registry.Find(w.DeviceId)?.TimeZoneId)
            .FirstOrDefault(id => !string.IsNullOrEmpty(id)) ?? "UTC";

        var bill = _billing.Build(siteId, day, tz, siteWindows);

        var anomalies = new List<Anomaly>();
        foreach (var group in siteWindows.GroupBy(w => w.DeviceId))
        {
            var ordered = group.OrderBy(w => w.WindowStart).ToList();
            anomalies.AddRange(_rules.Check(ordered[0].DeviceType, ordered));
        }

        return new DailyResult
        {
            Bill = bill,
            Anomalies = anomalies.OrderBy(a => a.WindowStart).ThenBy(a => a.DeviceId).ToList()
        };
    }
}
