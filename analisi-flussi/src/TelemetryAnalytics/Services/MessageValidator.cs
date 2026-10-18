using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

public class MessageValidator
{
    // Gli orologi dei dispositivi non sono sincronizzati: si accetta un po' di anticipo.
    private static readonly TimeSpan MaxClockSkew = TimeSpan.FromMinutes(5);

    private readonly TimeProvider _time;

    public MessageValidator(TimeProvider time)
    {
        _time = time;
    }

    public ValidationResult Validate(TelemetryMessage message)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(message.MessageId))
            result.Errors.Add("MessageId mancante");

        if (string.IsNullOrWhiteSpace(message.DeviceId))
            result.Errors.Add("DeviceId mancante");

        if (string.IsNullOrWhiteSpace(message.SiteId))
            result.Errors.Add("SiteId mancante");

        if (message.Timestamp > _time.GetUtcNow() + MaxClockSkew)
            result.Errors.Add("Timestamp nel futuro");

        if (message.Readings == null || message.Readings.Count == 0)
        {
            result.Errors.Add("Nessuna lettura");
            return result;
        }

        foreach (var reading in message.Readings)
        {
            switch (reading.Metric)
            {
                case Metric.Energy when reading.Value < 0:
                    result.Errors.Add("Energia negativa");
                    break;
                case Metric.Power when reading.Value < 0:
                    result.Errors.Add("Potenza negativa");
                    break;
                case Metric.Temperature when reading.Unit == "C" && (reading.Value < -50 || reading.Value > 150):
                    result.Errors.Add("Temperatura fuori scala");
                    break;
            }
        }

        return result;
    }
}
