using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class UnitsTests
{
    public static TheoryData<decimal, string, decimal?> KwhCases => new()
    {
        { 1500m, "Wh", 1.5m },
        { 1.25m, "kWh", 1.25m },
        { 1.5m, "MWh", 1500m },
        { -500m, "Wh", -0.5m },
        { 1m, "wh", null },
        { 1m, " kWh", null },
        { 1m, "", null }
    };

    [Theory]
    [MemberData(nameof(KwhCases))]
    public void ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(
        decimal value,
        string unit,
        decimal? expected)
    {
        Assert.Equal(expected, Units.ToKwh(value, unit));
    }

    public static TheoryData<decimal, string, decimal?> KwCases => new()
    {
        { 750m, "W", 0.75m },
        { 1.25m, "kW", 1.25m },
        { -500m, "W", -0.5m },
        { 1m, "w", null },
        { 1m, "MW", null },
        { 1m, "", null }
    };

    [Theory]
    [MemberData(nameof(KwCases))]
    public void ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(
        decimal value,
        string unit,
        decimal? expected)
    {
        Assert.Equal(expected, Units.ToKw(value, unit));
    }

    public static TheoryData<decimal, string, decimal?> CelsiusCases => new()
    {
        { 21.5m, "C", 21.5m },
        { 21.5m, "°C", 21.5m },
        { 32m, "F", 0m },
        { 212m, "°F", 100m },
        { -40m, "F", -40m },
        { 273.15m, "K", 0m },
        { 0m, "K", -273.15m },
        { 1m, "c", null },
        { 1m, "°K", null },
        { 1m, "", null }
    };

    [Theory]
    [MemberData(nameof(CelsiusCases))]
    public void ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(
        decimal value,
        string unit,
        decimal? expected)
    {
        Assert.Equal(expected, Units.ToCelsius(value, unit));
    }

    public static TheoryData<decimal, string, decimal?> VoltCases => new()
    {
        { 230m, "V", 230m },
        { 0.4m, "kV", 400m },
        { -0.23m, "kV", -230m },
        { 1m, "v", null },
        { 1m, "mV", null },
        { 1m, "", null }
    };

    [Theory]
    [MemberData(nameof(VoltCases))]
    public void ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(
        decimal value,
        string unit,
        decimal? expected)
    {
        Assert.Equal(expected, Units.ToVolt(value, unit));
    }
}
