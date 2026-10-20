namespace FlussiEnergia.Services;

// Conversioni verso le unità interne: kWh, kW, gradi Celsius, volt.
// Ritornano null se l'unità non è riconosciuta.
public static class Units
{
    public static decimal? ToKwh(decimal value, string unit) => unit switch
    {
        "Wh" => value / 1000m,
        "kWh" => value,
        "MWh" => value * 1000m,
        _ => null
    };

    public static decimal? ToKw(decimal value, string unit) => unit switch
    {
        "W" => value / 1000m,
        "kW" => value,
        _ => null
    };

    public static decimal? ToCelsius(decimal value, string unit) => unit switch
    {
        "C" or "°C" => value,
        "F" or "°F" => (value - 32m) * 5m / 9m,
        "K" => value - 273.15m,
        _ => null
    };

    public static decimal? ToVolt(decimal value, string unit) => unit switch
    {
        "V" => value,
        "kV" => value * 1000m,
        _ => null
    };
}
