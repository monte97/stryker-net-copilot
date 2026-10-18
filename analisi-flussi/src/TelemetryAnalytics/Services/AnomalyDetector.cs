using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

public class AnomalyDetector
{
    public const decimal OverheatingThresholdC = 85m;
    public const decimal SpikeFactor = 3m;
    public const int BaselineWindows = 4;
    public const int PowerLossWindows = 2;

    // Le finestre devono essere di un solo dispositivo, in ordine di tempo.
    public IReadOnlyList<Anomaly> Detect(IReadOnlyList<DeviceWindow> windows)
    {
        var anomalies = new List<Anomaly>();

        for (var i = 0; i < windows.Count; i++)
        {
            var current = windows[i];

            if (current.MaxTemperatureC > OverheatingThresholdC)
            {
                anomalies.Add(new Anomaly
                {
                    DeviceId = current.DeviceId,
                    WindowStart = current.WindowStart,
                    Type = AnomalyType.Overheating,
                    Detail = $"Temperatura massima {current.MaxTemperatureC} C"
                });
            }

            // Il picco si valuta solo con una base di riferimento completa.
            if (i >= BaselineWindows)
            {
                var baseline = windows.Skip(i - BaselineWindows).Take(BaselineWindows).Average(w => w.EnergyKwh);
                if (baseline > 0 && current.EnergyKwh > baseline * SpikeFactor)
                {
                    anomalies.Add(new Anomaly
                    {
                        DeviceId = current.DeviceId,
                        WindowStart = current.WindowStart,
                        Type = AnomalyType.EnergySpike,
                        Detail = $"Energia {current.EnergyKwh} kWh contro una media di {baseline:0.###}"
                    });
                }
            }

            // Perdita di potenza: potenza media a zero per finestre consecutive,
            // segnalata una volta sola quando si raggiunge la soglia.
            var zeroRun = 0;
            for (var j = i; j >= 0 && windows[j].AveragePowerKw == 0m; j--)
                zeroRun++;

            if (zeroRun == PowerLossWindows)
            {
                anomalies.Add(new Anomaly
                {
                    DeviceId = current.DeviceId,
                    WindowStart = current.WindowStart,
                    Type = AnomalyType.PowerLoss,
                    Detail = $"Potenza a zero da {zeroRun} finestre"
                });
            }
        }

        return anomalies;
    }
}
