using FlussiEnergia.Contracts;
using FlussiEnergia.Models;

namespace FlussiEnergia.Services;

// Aggiunge al messaggio i dati di anagrafica del dispositivo.
public class Enricher
{
    private readonly IDeviceRegistry _registry;

    public Enricher(IDeviceRegistry registry)
    {
        _registry = registry;
    }

    public (EnrichedMessage? Message, EnrichStatus Status) Enrich(RawMessage msg)
    {
        var device = _registry.Find(msg.DeviceId);
        if (device == null)
            return (null, EnrichStatus.UnknownDevice);

        if (!device.Active)
            return (null, EnrichStatus.Inactive);

        return (new EnrichedMessage { Message = msg, Device = device }, EnrichStatus.Ok);
    }
}
