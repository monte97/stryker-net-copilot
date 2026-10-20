using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Mappatura verso la tabella window_aggregates.
public static class RowMapper
{
    public static WindowRow ToRow(WindowAggregate w) => new()
    {
        Key = $"{w.DeviceId}|{w.WindowStart.UtcDateTime:yyyyMMddHHmm}",
        DeviceId = w.DeviceId,
        SiteId = w.SiteId,
        WindowStartUtc = w.WindowStart.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"),
        EnergyWh = (long)Math.Round(w.EnergyKwh * 1000m, MidpointRounding.AwayFromZero),
        MaxTempDeciC = w.MaxTempC is decimal t ? (int)Math.Round(t * 10m, MidpointRounding.AwayFromZero) : null,
        AvgPowerW = w.AvgPowerKw is decimal p ? (int)Math.Round(p * 1000m, MidpointRounding.AwayFromZero) : null,
        MinVoltageDeciV = w.MinVoltageV is decimal v ? (int)Math.Round(v * 10m, MidpointRounding.AwayFromZero) : null,
        Messages = w.MessageCount
    };

    // Unisce le righe con la stessa chiave prima della scrittura, sommando energia e messaggi.
    // Con il controllo dei ritardi in BatchProcessor non dovrebbero esserci doppioni; il metodo
    // è rimasto da quando le righe arrivavano anche dal vecchio importatore CSV.
    public static List<WindowRow> Merge(IEnumerable<WindowRow> rows)
    {
        var merged = new Dictionary<string, WindowRow>();
        foreach (var r in rows)
        {
            if (!merged.TryGetValue(r.Key, out var m))
            {
                merged[r.Key] = new WindowRow
                {
                    Key = r.Key,
                    DeviceId = r.DeviceId,
                    SiteId = r.SiteId,
                    WindowStartUtc = r.WindowStartUtc,
                    EnergyWh = r.EnergyWh,
                    MaxTempDeciC = r.MaxTempDeciC,
                    AvgPowerW = r.AvgPowerW,
                    MinVoltageDeciV = r.MinVoltageDeciV,
                    Messages = r.Messages
                };
                continue;
            }

            m.EnergyWh += r.EnergyWh;
            m.MaxTempDeciC = MaxOf(m.MaxTempDeciC, r.MaxTempDeciC);
            m.MinVoltageDeciV = MinOf(m.MinVoltageDeciV, r.MinVoltageDeciV);
            // Media pesata sui messaggi: approssimazione accettata, le righe non portano il numero di letture di potenza.
            if (r.AvgPowerW.HasValue)
            {
                m.AvgPowerW = m.AvgPowerW.HasValue
                    ? (int)Math.Round((m.AvgPowerW.Value * (decimal)m.Messages + r.AvgPowerW.Value * (decimal)r.Messages) / (m.Messages + r.Messages), MidpointRounding.AwayFromZero)
                    : r.AvgPowerW;
            }
            m.Messages += r.Messages;
        }

        return merged.Values.OrderBy(r => r.WindowStartUtc, StringComparer.Ordinal).ThenBy(r => r.DeviceId, StringComparer.Ordinal).ToList();
    }

    private static int? MaxOf(int? a, int? b) => a is null ? b : b is null ? a : Math.Max(a.Value, b.Value);

    private static int? MinOf(int? a, int? b) => a is null ? b : b is null ? a : Math.Min(a.Value, b.Value);
}
