using System.Text.Json;
using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class BatchProcessorTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-03-01T10:00:00Z");

    [Fact]
    public void Process_ReportsParserErrorForMalformedPayload()
    {
        var processor = CreateProcessor(Now);

        var stats = processor.Process(new[] { "{" });

        Assert.Equal(1, stats.Received);
        Assert.Equal(0, stats.Accepted);
        Assert.Equal(1, stats.Invalid);
        Assert.Equal(new[] { "json non valido" }, stats.Errors);
    }

    [Fact]
    public void Process_ReportsErrorForFuturePayload()
    {
        var processor = CreateProcessor(Now);

        var stats = processor.Process(new[]
        {
            Payload("future", Now.Add(BatchProcessor.MaxClockSkew).AddTicks(1))
        });

        Assert.Equal(1, stats.Received);
        Assert.Equal(0, stats.Accepted);
        Assert.Equal(1, stats.Invalid);
        Assert.Equal(new[] { "future: timestamp nel futuro" }, stats.Errors);
    }

    [Fact]
    public void Process_AcceptsTimestampAtMaximumClockSkew()
    {
        var processor = CreateProcessor(Now);

        var stats = processor.Process(new[]
        {
            Payload("boundary", Now.Add(BatchProcessor.MaxClockSkew))
        });

        Assert.Equal(1, stats.Accepted);
        Assert.Equal(0, stats.Invalid);
    }

    [Fact]
    public void Process_DropsLateMessagesAndAcceptsMessageAtNextWindowBoundary()
    {
        var processor = CreateProcessor(DateTimeOffset.Parse("2026-03-01T10:30:00Z"));

        var stats = processor.Process(new[]
        {
            Payload("late", DateTimeOffset.Parse("2026-03-01T10:00:00Z")),
            Payload("current", DateTimeOffset.Parse("2026-03-01T10:15:00Z"))
        });

        Assert.Equal(2, stats.Received);
        Assert.Equal(1, stats.Late);
        Assert.Equal(1, stats.Accepted);
        Assert.Empty(stats.Errors);
    }

    [Fact]
    public void Process_CountsUnknownAndInactiveDevicesWithoutAcceptingThem()
    {
        var registry = new StubDeviceRegistry(new Dictionary<string, DeviceInfo>
        {
            ["inactive"] = Device("inactive", active: false)
        });
        var processor = CreateProcessor(Now, registry);

        var stats = processor.Process(new[]
        {
            Payload("unknown-message", Now, "unknown"),
            Payload("inactive-message", Now, "inactive")
        });

        Assert.Equal(1, stats.UnknownDevice);
        Assert.Equal(1, stats.Inactive);
        Assert.Equal(0, stats.Accepted);
        Assert.Equal(0, stats.Invalid);
    }

    [Fact]
    public void Process_RejectsMessagesWithoutRecognizedUnits()
    {
        var processor = CreateProcessor(Now);

        var stats = processor.Process(new[]
        {
            Payload("unsupported", Now, unit: "joule")
        });

        Assert.Equal(1, stats.Invalid);
        Assert.Equal(0, stats.Accepted);
        Assert.Equal(new[] { "unsupported: nessuna lettura in un'unità riconosciuta" }, stats.Errors);
    }

    [Fact]
    public void Process_DeduplicatesMessageIdsAcrossBatches()
    {
        var processor = CreateProcessor(Now);

        var first = processor.Process(new[] { Payload("same", Now) });
        var second = processor.Process(new[] { Payload("same", Now) });

        Assert.Equal(1, first.Accepted);
        Assert.Equal(1, second.Duplicates);
        Assert.Equal(0, second.Accepted);
    }

    [Fact]
    public void Process_EvictsOldestIdsWhenDeduplicationCapacityIsExceeded()
    {
        var processor = CreateProcessor(Now, dedupCapacity: 1);

        var first = processor.Process(new[]
        {
            Payload("first", Now),
            Payload("second", Now)
        });
        var afterEviction = processor.Process(new[] { Payload("first", Now) });

        Assert.Equal(2, first.Accepted);
        Assert.Equal(1, afterEviction.Accepted);
        Assert.Equal(0, afterEviction.Duplicates);
    }

    [Fact]
    public void Process_KeepsIdsWhenDeduplicationCapacityIsExactlyReached()
    {
        var processor = CreateProcessor(Now, dedupCapacity: 2);

        var initial = processor.Process(new[]
        {
            Payload("first", Now),
            Payload("second", Now)
        });
        var firstReplay = processor.Process(new[] { Payload("first", Now) });
        var secondReplay = processor.Process(new[] { Payload("second", Now) });

        Assert.Equal(2, initial.Accepted);
        Assert.Equal(1, firstReplay.Duplicates);
        Assert.Equal(1, secondReplay.Duplicates);
        Assert.Equal(0, firstReplay.Accepted);
        Assert.Equal(0, secondReplay.Accepted);
    }

    [Fact]
    public void Process_FlushesClosedWindowsAndDoesNotSaveWhenNothingIsClosed()
    {
        var clock = new MutableTimeProvider(DateTimeOffset.Parse("2026-03-01T10:00:00Z"));
        var store = new RecordingWindowStore();
        var processor = CreateProcessor(clock, store);

        var first = processor.Process(new[]
        {
            Payload("window-message", DateTimeOffset.Parse("2026-03-01T09:45:00Z"), value: 1.25m)
        });

        Assert.Equal(0, first.Flushed);
        Assert.Empty(store.SavedBatches);

        clock.SetUtcNow(DateTimeOffset.Parse("2026-03-01T10:15:00Z"));
        var second = processor.Process(Array.Empty<string>());

        Assert.Equal(0, second.Received);
        Assert.Equal(1, second.Flushed);
        var rows = Assert.Single(store.SavedBatches);
        var row = Assert.Single(rows);
        Assert.Equal("device-1", row.DeviceId);
        Assert.Equal("site-1", row.SiteId);
        Assert.Equal("2026-03-01T09:45:00Z", row.WindowStartUtc);
        Assert.Equal(1250, row.EnergyWh);
        Assert.Equal(1, row.Messages);

        var third = processor.Process(Array.Empty<string>());
        Assert.Equal(0, third.Flushed);
        Assert.Single(store.SavedBatches);
    }

    private static BatchProcessor CreateProcessor(
        DateTimeOffset now,
        StubDeviceRegistry? registry = null,
        int dedupCapacity = 10_000) =>
        CreateProcessor(new MutableTimeProvider(now), new RecordingWindowStore(), registry, dedupCapacity);

    private static BatchProcessor CreateProcessor(
        MutableTimeProvider clock,
        RecordingWindowStore store,
        StubDeviceRegistry? registry = null,
        int dedupCapacity = 10_000) =>
        new(
            new MessageParser(),
            new Enricher(registry ?? new StubDeviceRegistry(new Dictionary<string, DeviceInfo>
            {
                ["device-1"] = Device("device-1")
            })),
            new WindowCalc(),
            store,
            clock,
            dedupCapacity);

    private static DeviceInfo Device(string deviceId, bool active = true) =>
        new()
        {
            DeviceId = deviceId,
            SiteId = "site-1",
            Type = DeviceType.Inverter,
            Active = active
        };

    private static string Payload(
        string messageId,
        DateTimeOffset timestamp,
        string deviceId = "device-1",
        decimal value = 1m,
        string unit = "kWh",
        string metric = "energy") =>
        JsonSerializer.Serialize(new
        {
            schema = 2,
            messageId,
            deviceId,
            timestamp,
            readings = new[] { new { m = metric, v = value, u = unit } }
        });

    private sealed class MutableTimeProvider(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset _now = now;

        public override DateTimeOffset GetUtcNow() => _now;

        public void SetUtcNow(DateTimeOffset value) => _now = value;
    }

    private sealed class StubDeviceRegistry(IReadOnlyDictionary<string, DeviceInfo> devices) : IDeviceRegistry
    {
        public DeviceInfo? Find(string deviceId) =>
            devices.TryGetValue(deviceId, out var device) ? device : null;
    }

    private sealed class RecordingWindowStore : IWindowStore
    {
        public List<IReadOnlyList<WindowRow>> SavedBatches { get; } = new();

        public void Save(IReadOnlyList<WindowRow> rows) => SavedBatches.Add(rows);
    }
}
