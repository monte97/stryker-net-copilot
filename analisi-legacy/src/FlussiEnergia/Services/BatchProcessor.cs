using FlussiEnergia.Contracts;
using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Il gestore chiamato dal consumer Kafka per ogni lotto di payload letti dal topic.
public class BatchProcessor
{
    public static readonly TimeSpan MaxClockSkew = TimeSpan.FromMinutes(5);

    private readonly MessageParser _parser;
    private readonly Enricher _enricher;
    private readonly WindowCalc _windows;
    private readonly IWindowStore _store;
    private readonly TimeProvider _clock;
    private readonly int _dedupCapacity;
    private readonly HashSet<string> _seen = new();
    private readonly Queue<string> _seenOrder = new();

    public BatchProcessor(MessageParser parser, Enricher enricher, WindowCalc windows, IWindowStore store, TimeProvider clock, int dedupCapacity = 10_000)
    {
        _parser = parser;
        _enricher = enricher;
        _windows = windows;
        _store = store;
        _clock = clock;
        _dedupCapacity = dedupCapacity;
    }

    public BatchStats Process(IEnumerable<string> payloads)
    {
        var stats = new BatchStats();
        var now = _clock.GetUtcNow();

        foreach (var payload in payloads)
        {
            stats.Received++;

            var msg = _parser.Parse(payload, out var error);
            if (msg == null)
            {
                stats.Invalid++;
                // Stryker disable once String : irraggiungibile, il parser imposta sempre l'errore quando ritorna null
                stats.Errors.Add(error ?? "errore sconosciuto");
                continue;
            }

            if (msg.Timestamp > now + MaxClockSkew)
            {
                stats.Invalid++;
                stats.Errors.Add($"{msg.MessageId}: timestamp nel futuro");
                continue;
            }

            // Una finestra già salvata non si riapre: il messaggio arriva troppo tardi.
            if (WindowCalc.StartOf(msg.Timestamp) + WindowCalc.Size <= now - WindowCalc.Size)
            {
                stats.Late++;
                continue;
            }

            if (!Remember(msg.MessageId))
            {
                stats.Duplicates++;
                continue;
            }

            var (enriched, status) = _enricher.Enrich(msg);
            if (status == EnrichStatus.UnknownDevice)
            {
                stats.UnknownDevice++;
                continue;
            }
            if (status == EnrichStatus.Inactive)
            {
                stats.Inactive++;
                continue;
            }

            if (!_windows.Add(enriched!))
            {
                stats.Invalid++;
                stats.Errors.Add($"{msg.MessageId}: nessuna lettura in un'unità riconosciuta");
                continue;
            }

            stats.Accepted++;
        }

        // Le finestre chiuse da almeno una finestra intera vengono salvate e tolte dalla memoria.
        var closed = _windows.Drain(now - WindowCalc.Size);
        if (closed.Count > 0)
            _store.Save(RowMapper.Merge(closed.Select(RowMapper.ToRow)));
        stats.Flushed = closed.Count;

        return stats;
    }

    private bool Remember(string messageId)
    {
        if (_seen.Contains(messageId))
            return false;

        _seen.Add(messageId);
        _seenOrder.Enqueue(messageId);
        if (_seenOrder.Count > _dedupCapacity)
            _seen.Remove(_seenOrder.Dequeue());

        return true;
    }
}
