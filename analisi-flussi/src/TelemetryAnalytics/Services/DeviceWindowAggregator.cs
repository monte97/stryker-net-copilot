using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

// Accumula le letture normalizzate per dispositivo e finestra.
public class DeviceWindowAggregator
{
    private readonly Dictionary<(string DeviceId, DateTimeOffset WindowStart), DeviceWindow> _windows = new();

    public void Add(TelemetryMessage message, DateTimeOffset windowStart)
    {
        var key = (message.DeviceId, windowStart);
        if (!_windows.TryGetValue(key, out var window))
        {
            window = new DeviceWindow
            {
                DeviceId = message.DeviceId,
                SiteId = message.SiteId,
                WindowStart = windowStart
            };
            _windows[key] = window;
        }

        window.MessageCount++;

        foreach (var reading in message.Readings)
        {
            switch (reading.Metric)
            {
                case Metric.Energy:
                    window.EnergyKwh += reading.Value;
                    break;
                case Metric.Temperature:
                    if (window.MaxTemperatureC == null || reading.Value > window.MaxTemperatureC)
                        window.MaxTemperatureC = reading.Value;
                    break;
                case Metric.Power:
                    window.PowerSumKw += reading.Value;
                    window.PowerReadings++;
                    break;
            }
        }
    }

    public IReadOnlyList<DeviceWindow> Windows => _windows.Values
        .OrderBy(w => w.WindowStart)
        .ThenBy(w => w.DeviceId)
        .ToList();

    public IReadOnlyList<DeviceWindow> WindowsFor(string deviceId) => _windows.Values
        .Where(w => w.DeviceId == deviceId)
        .OrderBy(w => w.WindowStart)
        .ToList();
}
