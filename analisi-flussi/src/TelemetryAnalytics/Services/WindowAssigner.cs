namespace TelemetryAnalytics.Services;

// Finestre fisse di 15 minuti allineate all'ora UTC. Il watermark è il timestamp più
// alto visto finora: un evento è in ritardo se la sua finestra si è chiusa da più del
// ritardo ammesso rispetto al watermark.
public class WindowAssigner
{
    public static readonly TimeSpan WindowSize = TimeSpan.FromMinutes(15);

    private readonly TimeSpan _allowedLateness;
    private DateTimeOffset _watermark = DateTimeOffset.MinValue;

    public WindowAssigner(TimeSpan allowedLateness)
    {
        _allowedLateness = allowedLateness;
    }

    public DateTimeOffset Watermark => _watermark;

    public static DateTimeOffset WindowStartFor(DateTimeOffset timestamp)
    {
        var utc = timestamp.ToUniversalTime();
        var ticksIntoWindow = utc.Ticks % WindowSize.Ticks;
        return new DateTimeOffset(utc.Ticks - ticksIntoWindow, TimeSpan.Zero);
    }

    public bool TryAssign(DateTimeOffset timestamp, out DateTimeOffset windowStart)
    {
        windowStart = WindowStartFor(timestamp);
        var windowEnd = windowStart + WindowSize;

        if (windowEnd + _allowedLateness <= _watermark)
            return false;

        if (timestamp > _watermark)
            _watermark = timestamp;

        return true;
    }
}
