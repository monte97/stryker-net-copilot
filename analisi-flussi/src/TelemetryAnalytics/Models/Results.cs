namespace TelemetryAnalytics.Models;

public class ValidationResult
{
    public List<string> Errors { get; } = new();
    public bool IsValid => Errors.Count == 0;
}

public enum ProcessingOutcome
{
    Accepted,
    Invalid,
    Duplicate,
    Late
}

// Aggregato di un dispositivo su una finestra di 15 minuti.
public class DeviceWindow
{
    public string DeviceId { get; set; } = string.Empty;
    public string SiteId { get; set; } = string.Empty;
    public DateTimeOffset WindowStart { get; set; }
    public decimal EnergyKwh { get; set; }
    public decimal? MaxTemperatureC { get; set; }
    public decimal PowerSumKw { get; set; }
    public int PowerReadings { get; set; }
    public int MessageCount { get; set; }

    public decimal? AveragePowerKw => PowerReadings == 0 ? null : PowerSumKw / PowerReadings;
}

public class Anomaly
{
    public string DeviceId { get; set; } = string.Empty;
    public DateTimeOffset WindowStart { get; set; }
    public AnomalyType Type { get; set; }
    public string Detail { get; set; } = string.Empty;
}

public enum AnomalyType
{
    Overheating,
    EnergySpike,
    PowerLoss
}

public class SiteReport
{
    public string SiteId { get; set; } = string.Empty;
    public DateOnly Day { get; set; }
    public decimal EnergyKwh { get; set; }
    public decimal CostEur { get; set; }
    public decimal PeakAveragePowerKw { get; set; }
    public int DevicesReporting { get; set; }
}
