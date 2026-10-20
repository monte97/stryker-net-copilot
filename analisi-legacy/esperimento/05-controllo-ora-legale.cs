#:project ../src/FlussiEnergia/FlussiEnergia.csproj
using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;
var bc = new BillingCalc(new T());
foreach (var (day, startUtc) in new[] { (new DateOnly(2026, 3, 29), new DateTimeOffset(2026, 3, 28, 23, 0, 0, TimeSpan.Zero)), (new DateOnly(2026, 10, 25), new DateTimeOffset(2026, 10, 24, 22, 0, 0, TimeSpan.Zero)), (new DateOnly(2026, 10, 26), new DateTimeOffset(2026, 10, 25, 23, 0, 0, TimeSpan.Zero)) })
{
    var ws = new List<WindowAggregate>();
    for (var t = startUtc.AddHours(-3); t < startUtc.AddHours(30); t += WindowCalc.Size)
        ws.Add(new WindowAggregate { DeviceId = "m", SiteId = "s", WindowStart = t, EnergyKwh = 1m });
    var b = bc.Build("s", day, "Europe/Rome", ws);
    Console.WriteLine($"{day} {day.DayOfWeek}: finestre={b.Windows} kWh={b.TotalKwh} fasce={string.Join(",", b.EnergyByBand.Select(kv => kv.Key + ":" + kv.Value))}");
}
class T : ITariffProvider { public decimal PriceFor(string s, TariffBand b) => 1m; public bool IsHoliday(DateOnly d) => false; }
