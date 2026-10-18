using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

// Il gestore chiamato dal consumer Kafka per ogni messaggio del topic "telemetry.raw".
public class TelemetryPipeline
{
    private readonly MessageValidator _validator;
    private readonly Deduplicator _deduplicator;
    private readonly UnitNormalizer _normalizer;
    private readonly WindowAssigner _windows;
    private readonly DeviceWindowAggregator _aggregator;

    public TelemetryPipeline(
        MessageValidator validator,
        Deduplicator deduplicator,
        UnitNormalizer normalizer,
        WindowAssigner windows,
        DeviceWindowAggregator aggregator)
    {
        _validator = validator;
        _deduplicator = deduplicator;
        _normalizer = normalizer;
        _windows = windows;
        _aggregator = aggregator;
    }

    public ProcessingOutcome Process(TelemetryMessage message)
    {
        if (!_validator.Validate(message).IsValid)
            return ProcessingOutcome.Invalid;

        if (_deduplicator.IsDuplicate(message))
            return ProcessingOutcome.Duplicate;

        if (!_windows.TryAssign(message.Timestamp, out var windowStart))
            return ProcessingOutcome.Late;

        _aggregator.Add(_normalizer.Normalize(message), windowStart);
        return ProcessingOutcome.Accepted;
    }
}
