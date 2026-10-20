using System.Globalization;
using System.Text.Json;
using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Parsing dei payload del topic "energy.raw".
//
// Schema 1 (firmware 2.x), una lettura per messaggio, chiavi corte:
//   {"id":"m-1","dev":"inv-7","ts":"2026-03-01T10:00:00Z","metric":"energy","val":125.5,"unit":"Wh"}
// Schema 2 (firmware 3.x), letture a lotti:
//   {"schema":2,"messageId":"m-2","deviceId":"inv-7","timestamp":"2026-03-01T10:00:05Z",
//    "readings":[{"m":"energy","v":125.5,"u":"Wh"},{"m":"temp","v":41.2,"u":"C"}]}
// Lo schema 1 non ha il campo "schema".
public class MessageParser
{
    public RawMessage? Parse(string json, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(json))
        {
            error = "payload vuoto";
            return null;
        }

        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            error = "json non valido";
            return null;
        }

        using (doc)
        {
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                error = "atteso un oggetto";
                return null;
            }

            var schema = 1;
            if (root.TryGetProperty("schema", out var s))
            {
                if (s.ValueKind != JsonValueKind.Number || !s.TryGetInt32(out schema))
                {
                    error = "schema non valido";
                    return null;
                }
            }

            var msg = new RawMessage { SchemaVersion = schema };

            if (schema == 1)
            {
                msg.MessageId = Str(root, "id");
                msg.DeviceId = Str(root, "dev");
                if (!TryTime(root, "ts", out var ts))
                {
                    error = "timestamp mancante o non valido";
                    return null;
                }
                msg.Timestamp = ts;

                var r = ParseReading(root, "metric", "val", "unit", out error);
                if (r == null)
                    return null;
                msg.Readings.Add(r);
            }
            else if (schema == 2)
            {
                msg.MessageId = Str(root, "messageId");
                msg.DeviceId = Str(root, "deviceId");
                if (!TryTime(root, "timestamp", out var ts))
                {
                    error = "timestamp mancante o non valido";
                    return null;
                }
                msg.Timestamp = ts;

                if (!root.TryGetProperty("readings", out var arr) || arr.ValueKind != JsonValueKind.Array)
                {
                    error = "readings mancante";
                    return null;
                }

                foreach (var item in arr.EnumerateArray())
                {
                    var r = ParseReading(item, "m", "v", "u", out error);
                    if (r == null)
                        return null;
                    msg.Readings.Add(r);
                }

                if (msg.Readings.Count == 0)
                {
                    error = "nessuna lettura";
                    return null;
                }
            }
            else
            {
                error = $"schema {schema} non supportato";
                return null;
            }

            if (string.IsNullOrWhiteSpace(msg.MessageId))
            {
                error = "id messaggio mancante";
                return null;
            }
            if (string.IsNullOrWhiteSpace(msg.DeviceId))
            {
                error = "dispositivo mancante";
                return null;
            }

            return msg;
        }
    }

    private static Reading? ParseReading(JsonElement e, string metricKey, string valueKey, string unitKey, out string? error)
    {
        error = null;
        var name = Str(e, metricKey).Trim().ToLowerInvariant();

        Metric metric;
        switch (name)
        {
            case "energy":
            case "e":
                metric = Metric.Energy;
                break;
            case "temperature":
            case "temp":
                metric = Metric.Temperature;
                break;
            case "power":
            case "p":
                metric = Metric.Power;
                break;
            case "voltage":
            case "v":
                metric = Metric.Voltage;
                break;
            default:
                error = $"metrica sconosciuta: '{name}'";
                return null;
        }

        if (!e.TryGetProperty(valueKey, out var v) || v.ValueKind != JsonValueKind.Number)
        {
            error = $"valore mancante per {name}";
            return null;
        }

        return new Reading { Metric = metric, Value = v.GetDecimal(), Unit = Str(e, unitKey) };
    }

    private static string Str(JsonElement e, string key) =>
        e.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString()! : string.Empty;

    private static bool TryTime(JsonElement e, string key, out DateTimeOffset ts)
    {
        ts = default;
        return e.TryGetProperty(key, out var p)
            && p.ValueKind == JsonValueKind.String
            && DateTimeOffset.TryParse(p.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out ts);
    }
}
