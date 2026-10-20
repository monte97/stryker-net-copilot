#:project ../src/FlussiEnergia/FlussiEnergia.csproj
using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;

void Check(bool ok, string what) { Console.WriteLine((ok ? "ok   " : "FAIL ") + what); if (!ok) Environment.ExitCode = 1; }

var reg = new Reg();
var store = new Store();
var clock = new Clock { Now = new DateTimeOffset(2026, 3, 2, 11, 20, 0, TimeSpan.Zero) }; // lunedì
var wc = new WindowCalc();
var bp = new BatchProcessor(new MessageParser(), new Enricher(reg), wc, store, clock);

var v1 = """{"id":"a1","dev":"m-1","ts":"2026-03-02T11:00:10Z","metric":"energy","val":500,"unit":"Wh"}""";
var v1low = """{"id":"a2","dev":"m-1","ts":"2026-03-02T11:01:10Z","metric":"e","val":250,"unit":"wh"}""";
var v2 = """{"schema":2,"messageId":"b1","deviceId":"m-1","timestamp":"2026-03-02T11:02:00Z","readings":[{"m":"energy","v":0.1,"u":"kWh"},{"m":"energy","v":0.2,"u":"kWh"},{"m":"temp","v":40,"u":"C"},{"m":"temp","v":45,"u":"C"},{"m":"p","v":2000,"u":"W"},{"m":"p","v":4,"u":"kW"},{"m":"v","v":230,"u":"V"},{"m":"v","v":220,"u":"V"}]}""";
var dup = v2;
var late = """{"id":"c1","dev":"m-1","ts":"2026-03-02T10:40:00Z","metric":"energy","val":1,"unit":"Wh"}""";
var unknown = """{"id":"d1","dev":"zz","ts":"2026-03-02T11:16:00Z","metric":"energy","val":1,"unit":"Wh"}""";
var inactive = """{"id":"d2","dev":"old","ts":"2026-03-02T11:16:00Z","metric":"energy","val":1,"unit":"Wh"}""";
var future = """{"id":"d3","dev":"m-1","ts":"2026-03-02T11:30:00Z","metric":"energy","val":1,"unit":"Wh"}""";
var badunit = """{"id":"d4","dev":"m-1","ts":"2026-03-02T11:16:00Z","metric":"energy","val":1,"unit":"J"}""";
var open = """{"id":"d5","dev":"m-1","ts":"2026-03-02T11:16:00Z","metric":"energy","val":1000,"unit":"Wh"}""";

var st = bp.Process(new[] { v1, v1low, v2, dup, late, unknown, inactive, future, badunit, open, "nope" });
Check(st.Received == 11, "received");
Check(st.Accepted == 4, $"accepted 4 got {st.Accepted}");
Check(st.Late == 1 && st.Duplicates == 1 && st.UnknownDevice == 1 && st.Inactive == 1 && st.Invalid == 3, "counters");
clock.Now = new DateTimeOffset(2026, 3, 2, 11, 31, 0, TimeSpan.Zero);
var stf = bp.Process(Array.Empty<string>());
Check(stf.Flushed == 1, $"flush 11:00 window at 11:31, got {stf.Flushed}");
Console.WriteLine($"stats acc={st.Accepted} inv={st.Invalid} dup={st.Duplicates} late={st.Late} unk={st.UnknownDevice} inact={st.Inactive} flushed={st.Flushed}");
var row = store.Rows.Single(r => r.WindowStartUtc == "2026-03-02T11:00:00Z");
Check(row.EnergyWh == 1050, $"energy 500+250+100+200 = 1050 Wh, got {row.EnergyWh}");
Check(row.MaxTempDeciC == 450, "max temp 45.0");
Check(row.AvgPowerW == 3000, "avg power (2+4)/2 kW");
Check(row.MinVoltageDeciV == 2200, "min volt 220");
Check(row.Messages == 3, "3 messages");

// late: un messaggio vecchio di 1h dopo il flush
var st2 = bp.Process(new[] { """{"id":"e1","dev":"m-1","ts":"2026-03-02T10:00:00Z","metric":"energy","val":1,"unit":"Wh"}""" });
Check(st2.Late == 1, "late rejected");
var st3 = bp.Process(new[] { """{"id":"e2","dev":"m-1","ts":"2026-03-02T11:14:00Z","metric":"energy","val":1,"unit":"Wh"}""" });
Check(st3.Late == 1, "message for already flushed window rejected");

// billing con DST: domenica 29/3/2026 in Europe/Rome si passa alle 2 -> 3
var tariffs = new Tariffs();
var bc = new BillingCalc(tariffs);
var ws = new List<WindowAggregate>();
var d = new DateTimeOffset(2026, 3, 28, 22, 0, 0, TimeSpan.Zero); // 29/3 00:00 locali (UTC+1)
for (var t = d; t < d.AddHours(24); t += WindowCalc.Size)
    ws.Add(new WindowAggregate { DeviceId = "m-1", SiteId = "s1", WindowStart = t, EnergyKwh = 1m });
var bill = bc.Build("s1", new DateOnly(2026, 3, 29), "Europe/Rome", ws);
Check(bill.Windows == 92, $"DST day has 92 windows, got {bill.Windows}");
Check(bill.EnergyByBand.Keys.SequenceEqual(new[] { TariffBand.F3 }), "sunday all F3");
Check(bill.CostEur == 92 * 0.15m, $"cost {bill.CostEur}");

// weekday bands
Check(BillingCalc.BandFor(new DateTime(2026, 3, 2, 7, 30, 0), false) == TariffBand.F2, "mon 7:30 F2");
Check(BillingCalc.BandFor(new DateTime(2026, 3, 2, 8, 0, 0), false) == TariffBand.F1, "mon 8 F1");
Check(BillingCalc.BandFor(new DateTime(2026, 3, 2, 23, 0, 0), false) == TariffBand.F3, "mon 23 F3");
Check(BillingCalc.BandFor(new DateTime(2026, 3, 7, 10, 0, 0), false) == TariffBand.F2, "sat 10 F2");
Check(BillingCalc.BandFor(new DateTime(2026, 3, 2, 10, 0, 0), true) == TariffBand.F3, "holiday F3");

// rules
var rules = new DeviceRules();
var mw = new List<WindowAggregate>();
var s = new DateTimeOffset(2026, 3, 2, 0, 0, 0, TimeSpan.Zero);
for (var i = 0; i < 4; i++) mw.Add(new WindowAggregate { DeviceId = "m-1", WindowStart = s.AddMinutes(15 * i), EnergyKwh = 1m });
mw.Add(new WindowAggregate { DeviceId = "m-1", WindowStart = s.AddMinutes(60), EnergyKwh = 3.5m, MaxTempC = 71m });
mw.Add(new WindowAggregate { DeviceId = "m-1", WindowStart = s.AddMinutes(60 + 15 * 4), EnergyKwh = 1m, PowerSumKw = 51m, PowerCount = 1, MinVoltageV = 200m });
var an = rules.Check(DeviceType.Meter, mw);
foreach (var a in an) Console.WriteLine($"  {a.Kind} {a.WindowStart:HH:mm} {a.Detail}");
Check(an.Count(a => a.Kind == AnomalyKind.EnergySpike) == 1, "spike");
Check(an.Count(a => a.Kind == AnomalyKind.Overheating) == 1, "overheat");
Check(an.Count(a => a.Kind == AnomalyKind.DataGap) == 1, "gap of 3 > 2");
Check(an.Count(a => a.Kind == AnomalyKind.Overpower) == 1, "overpower");
Check(an.Count(a => a.Kind == AnomalyKind.Undervoltage) == 1, "undervoltage");

// daily job
var job = new DailyJob(reg, bc, rules);
var res = job.Run("s1", new DateOnly(2026, 3, 29), ws);
Check(res.Bill.Windows == 92 && res.Anomalies.Count == 0, "daily job");

class Reg : IDeviceRegistry
{
    public DeviceInfo? Find(string id) => id switch
    {
        "m-1" => new DeviceInfo { DeviceId = "m-1", SiteId = "s1", Type = DeviceType.Meter, TimeZoneId = "Europe/Rome" },
        "old" => new DeviceInfo { DeviceId = "old", SiteId = "s1", Active = false },
        _ => null
    };
}
class Store : IWindowStore { public List<WindowRow> Rows = new(); public void Save(IReadOnlyList<WindowRow> rows) => Rows.AddRange(rows); }
class Clock : TimeProvider { public DateTimeOffset Now; public override DateTimeOffset GetUtcNow() => Now; }
class Tariffs : ITariffProvider { public decimal PriceFor(string s, TariffBand b) => b switch { TariffBand.F1 => 0.3m, TariffBand.F2 => 0.2m, _ => 0.15m }; public bool IsHoliday(DateOnly d) => false; }
