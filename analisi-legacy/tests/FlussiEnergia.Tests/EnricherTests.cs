using FlussiEnergia.Contracts;
using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class EnricherTests
{
    [Fact]
    public void Enrich_ReturnsUnknownDeviceWhenRegistryDoesNotFindDevice()
    {
        var registry = new StubDeviceRegistry(null);
        var enricher = new Enricher(registry);
        var message = new RawMessage { DeviceId = "device-1" };

        var (enrichedMessage, status) = enricher.Enrich(message);

        Assert.Null(enrichedMessage);
        Assert.Equal(EnrichStatus.UnknownDevice, status);
        Assert.Equal("device-1", registry.LastDeviceId);
        Assert.Equal(1, registry.FindCallCount);
    }

    [Fact]
    public void Enrich_ReturnsInactiveWhenDeviceIsNotActive()
    {
        var device = new DeviceInfo { DeviceId = "device-1", Active = false };
        var registry = new StubDeviceRegistry(device);
        var enricher = new Enricher(registry);
        var message = new RawMessage { DeviceId = "device-1" };

        var (enrichedMessage, status) = enricher.Enrich(message);

        Assert.Null(enrichedMessage);
        Assert.Equal(EnrichStatus.Inactive, status);
        Assert.Equal("device-1", registry.LastDeviceId);
        Assert.Equal(1, registry.FindCallCount);
    }

    [Fact]
    public void Enrich_ReturnsMessageAndDeviceWhenDeviceIsActive()
    {
        var device = new DeviceInfo { DeviceId = "device-1", SiteId = "site-1", Active = true };
        var registry = new StubDeviceRegistry(device);
        var enricher = new Enricher(registry);
        var message = new RawMessage { DeviceId = "device-1", MessageId = "message-1" };

        var (enrichedMessage, status) = enricher.Enrich(message);

        Assert.Equal(EnrichStatus.Ok, status);
        Assert.NotNull(enrichedMessage);
        Assert.Same(message, enrichedMessage.Message);
        Assert.Same(device, enrichedMessage.Device);
        Assert.Equal("device-1", registry.LastDeviceId);
        Assert.Equal(1, registry.FindCallCount);
    }

    private sealed class StubDeviceRegistry(DeviceInfo? device) : IDeviceRegistry
    {
        public string? LastDeviceId { get; private set; }
        public int FindCallCount { get; private set; }

        public DeviceInfo? Find(string deviceId)
        {
            LastDeviceId = deviceId;
            FindCallCount++;
            return device;
        }
    }
}
