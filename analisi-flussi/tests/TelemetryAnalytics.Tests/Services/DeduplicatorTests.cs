using TelemetryAnalytics.Models;
using TelemetryAnalytics.Services;

namespace TelemetryAnalytics.Tests.Services;

public class DeduplicatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRangeException(int capacity)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Deduplicator(capacity));

        Assert.Equal("capacity", exception.ParamName);
    }

    [Fact]
    public void IsDuplicate_FirstMessage_ReturnsFalse()
    {
        var deduplicator = new Deduplicator();

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10));

        Assert.False(isDuplicate);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(9)]
    public void IsDuplicate_OffsetNotGreaterThanLastSeenInPartition_ReturnsTrue(long offset)
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-2", partition: 0, offset));

        Assert.True(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_GreaterOffsetInSamePartition_ReturnsFalse()
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-2", partition: 0, offset: 11));

        Assert.False(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_OffsetsAreTrackedIndependentlyPerPartition()
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-2", partition: 1, offset: 10));

        Assert.False(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_RecentlySeenMessageIdInDifferentPartition_ReturnsTrue()
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-1", partition: 1, offset: 0));

        Assert.True(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_MessageIdDuplicateDoesNotAdvancePartitionOffset()
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));
        Assert.True(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 12)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-2", partition: 0, offset: 11));

        Assert.False(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_StaleOffsetDoesNotRememberItsMessageId()
    {
        var deduplicator = new Deduplicator();
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 10)));
        Assert.True(deduplicator.IsDuplicate(CreateMessage("message-2", partition: 0, offset: 9)));

        var isDuplicate = deduplicator.IsDuplicate(CreateMessage("message-2", partition: 1, offset: 0));

        Assert.False(isDuplicate);
    }

    [Fact]
    public void IsDuplicate_WhenCapacityIsExceeded_EvictsOldestMessageId()
    {
        var deduplicator = new Deduplicator(capacity: 2);
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-1", partition: 0, offset: 1)));
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-2", partition: 1, offset: 1)));
        Assert.False(deduplicator.IsDuplicate(CreateMessage("message-3", partition: 2, offset: 1)));

        var isEvictedIdDuplicate = deduplicator.IsDuplicate(CreateMessage("message-1", partition: 3, offset: 1));
        var isNewestIdDuplicate = deduplicator.IsDuplicate(CreateMessage("message-3", partition: 4, offset: 1));

        Assert.False(isEvictedIdDuplicate);
        Assert.True(isNewestIdDuplicate);
    }

    private static TelemetryMessage CreateMessage(string messageId, int partition, long offset) =>
        new()
        {
            MessageId = messageId,
            Partition = partition,
            Offset = offset
        };
}
