using TelemetryAnalytics.Models;

namespace TelemetryAnalytics.Services;

// Kafka garantisce at-least-once: dopo un rebalance lo stesso messaggio può tornare.
// Si scarta per offset già visto sulla partizione e, come rete di sicurezza per i
// reinvii del dispositivo, per MessageId visto di recente.
public class Deduplicator
{
    private readonly Dictionary<int, long> _lastOffsetByPartition = new();
    private readonly Queue<string> _recentIds = new();
    private readonly HashSet<string> _recentIdSet = new();
    private readonly int _capacity;

    public Deduplicator(int capacity = 10_000)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    public bool IsDuplicate(TelemetryMessage message)
    {
        if (_lastOffsetByPartition.TryGetValue(message.Partition, out var lastOffset)
            && message.Offset <= lastOffset)
        {
            return true;
        }

        if (_recentIdSet.Contains(message.MessageId))
            return true;

        _lastOffsetByPartition[message.Partition] = message.Offset;
        Remember(message.MessageId);
        return false;
    }

    private void Remember(string messageId)
    {
        _recentIds.Enqueue(messageId);
        _recentIdSet.Add(messageId);

        if (_recentIds.Count > _capacity)
        {
            var oldest = _recentIds.Dequeue();
            _recentIdSet.Remove(oldest);
        }
    }
}
