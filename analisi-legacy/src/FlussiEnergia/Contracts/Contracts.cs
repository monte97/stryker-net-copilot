using FlussiEnergia.Models;

namespace FlussiEnergia.Contracts;

// Anagrafica dei dispositivi (servizio device-registry).
public interface IDeviceRegistry
{
    DeviceInfo? Find(string deviceId);
}

// Prezzi e calendario (servizio tariffs).
public interface ITariffProvider
{
    decimal PriceFor(string siteId, TariffBand band);
    bool IsHoliday(DateOnly day);
}

// Scrittura delle finestre chiuse (tabella window_aggregates).
public interface IWindowStore
{
    void Save(IReadOnlyList<WindowRow> rows);
}
