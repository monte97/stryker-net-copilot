using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

// I dispositivi più vecchi inviano Wh, W e gradi Fahrenheit. Da qui in poi si ragiona
// solo in kWh, kW e gradi Celsius.
public class UnitNormalizer
{
    public Reading Normalize(Reading reading)
    {
        var (value, unit) = (reading.Metric, reading.Unit) switch
        {
            (Metric.Energy, "Wh") => (reading.Value / 1000m, "kWh"),
            (Metric.Energy, "kWh") => (reading.Value, "kWh"),
            (Metric.Power, "W") => (reading.Value / 1000m, "kW"),
            (Metric.Power, "kW") => (reading.Value, "kW"),
            (Metric.Temperature, "F") => ((reading.Value - 32m) * 5m / 9m, "C"),
            (Metric.Temperature, "C") => (reading.Value, "C"),
            _ => throw new ArgumentException($"Unità {reading.Unit} non supportata per {reading.Metric}")
        };

        return new Reading { Metric = reading.Metric, Value = value, Unit = unit };
    }

    public TelemetryMessage Normalize(TelemetryMessage message)
    {
        return new TelemetryMessage
        {
            MessageId = message.MessageId,
            DeviceId = message.DeviceId,
            SiteId = message.SiteId,
            Timestamp = message.Timestamp,
            Partition = message.Partition,
            Offset = message.Offset,
            Readings = message.Readings.Select(Normalize).ToList()
        };
    }
}
