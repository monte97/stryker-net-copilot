using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class WindowAssignerTests
{
    [Fact]
    public void WindowStartFor_TimestampAtWindowStart_ReturnsSameTimestamp()
    {
        var timestamp = Utc(2026, 10, 19, 12, 30);

        var windowStart = WindowAssigner.WindowStartFor(timestamp);

        Assert.Equal(timestamp, windowStart);
        Assert.Equal(TimeSpan.Zero, windowStart.Offset);
    }

    [Theory]
    [InlineData(14, 59, 0)]
    [InlineData(15, 0, 15)]
    [InlineData(29, 59, 15)]
    [InlineData(30, 0, 30)]
    public void WindowStartFor_TimestampNearWindowBoundary_ReturnsUtcAlignedStart(
        int minute,
        int second,
        int expectedMinute)
    {
        var timestamp = Utc(2026, 10, 19, 12, minute, second);

        var windowStart = WindowAssigner.WindowStartFor(timestamp);

        Assert.Equal(Utc(2026, 10, 19, 12, expectedMinute), windowStart);
    }

    [Fact]
    public void WindowStartFor_NonUtcTimestamp_UsesUtcWindowBoundary()
    {
        var timestamp = new DateTimeOffset(2026, 10, 19, 12, 14, 0, TimeSpan.FromHours(2));

        var windowStart = WindowAssigner.WindowStartFor(timestamp);

        Assert.Equal(Utc(2026, 10, 19, 10, 0), windowStart);
    }

    [Fact]
    public void Constructor_WatermarkStartsAtMinimumValue()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);

        Assert.Equal(DateTimeOffset.MinValue, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_OnTimeTimestamp_AssignsWindowAndAdvancesWatermark()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);
        var timestamp = Utc(2026, 10, 19, 12, 7);

        var assigned = assigner.TryAssign(timestamp, out var windowStart);

        Assert.True(assigned);
        Assert.Equal(Utc(2026, 10, 19, 12, 0), windowStart);
        Assert.Equal(timestamp, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_NewerTimestamp_AdvancesWatermark()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);
        assigner.TryAssign(Utc(2026, 10, 19, 12, 7), out _);
        var newerTimestamp = Utc(2026, 10, 19, 12, 8);

        var assigned = assigner.TryAssign(newerTimestamp, out _);

        Assert.True(assigned);
        Assert.Equal(newerTimestamp, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_OutOfOrderTimestampWithinOpenWindow_AssignsWithoutRegressingWatermark()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);
        var watermark = Utc(2026, 10, 19, 12, 14);
        assigner.TryAssign(watermark, out _);
        var earlierTimestamp = Utc(2026, 10, 19, 12, 1);

        var assigned = assigner.TryAssign(earlierTimestamp, out var windowStart);

        Assert.True(assigned);
        Assert.Equal(Utc(2026, 10, 19, 12, 0), windowStart);
        Assert.Equal(watermark, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_WindowClosedAtWatermark_RejectsTimestampAndReturnsItsWindow()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);
        var watermark = Utc(2026, 10, 19, 12, 15);
        assigner.TryAssign(watermark, out _);

        var assigned = assigner.TryAssign(Utc(2026, 10, 19, 12, 14), out var windowStart);

        Assert.False(assigned);
        Assert.Equal(Utc(2026, 10, 19, 12, 0), windowStart);
        Assert.Equal(watermark, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_WindowNotYetClosedAtWatermark_AcceptsTimestamp()
    {
        var assigner = new WindowAssigner(TimeSpan.Zero);
        assigner.TryAssign(Utc(2026, 10, 19, 12, 14, 59), out _);

        var assigned = assigner.TryAssign(Utc(2026, 10, 19, 12, 1), out _);

        Assert.True(assigned);
    }

    [Fact]
    public void TryAssign_AllowedLatenessKeepsRecentlyClosedWindowOpen()
    {
        var assigner = new WindowAssigner(TimeSpan.FromMinutes(5));
        assigner.TryAssign(Utc(2026, 10, 19, 12, 19), out _);

        var assigned = assigner.TryAssign(Utc(2026, 10, 19, 12, 1), out _);

        Assert.True(assigned);
    }

    [Fact]
    public void TryAssign_WindowClosedAfterAllowedLateness_RejectsTimestamp()
    {
        var assigner = new WindowAssigner(TimeSpan.FromMinutes(5));
        var watermark = Utc(2026, 10, 19, 12, 20);
        assigner.TryAssign(watermark, out _);

        var assigned = assigner.TryAssign(Utc(2026, 10, 19, 12, 1), out _);

        Assert.False(assigned);
        Assert.Equal(watermark, assigner.Watermark);
    }

    [Fact]
    public void TryAssign_AllowedLatenessIsMeasuredAgainstUtcWindowForOffsetTimestamp()
    {
        var assigner = new WindowAssigner(TimeSpan.FromMinutes(5));
        assigner.TryAssign(Utc(2026, 10, 19, 10, 20), out _);
        var timestamp = new DateTimeOffset(2026, 10, 19, 12, 1, 0, TimeSpan.FromHours(2));

        var assigned = assigner.TryAssign(timestamp, out var windowStart);

        Assert.False(assigned);
        Assert.Equal(Utc(2026, 10, 19, 10, 0), windowStart);
    }

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute, int second = 0) =>
        new(year, month, day, hour, minute, second, TimeSpan.Zero);
}
