using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class RowMapperTests
{
    [Fact]
    public void ToRow_MapsValuesInUtcAndRoundsMidpointsAwayFromZero()
    {
        var aggregate = new WindowAggregate
        {
            DeviceId = "device-1",
            SiteId = "site-1",
            WindowStart = DateTimeOffset.Parse("2026-03-01T10:14:59+02:00"),
            EnergyKwh = 1.2345m,
            MaxTempC = 20.05m,
            PowerSumKw = 2.469m,
            PowerCount = 2,
            MinVoltageV = 229.95m,
            MessageCount = 3
        };

        var row = RowMapper.ToRow(aggregate);

        Assert.Equal("device-1|202603010814", row.Key);
        Assert.Equal("device-1", row.DeviceId);
        Assert.Equal("site-1", row.SiteId);
        Assert.Equal("2026-03-01T08:14:59Z", row.WindowStartUtc);
        Assert.Equal(1235L, row.EnergyWh);
        Assert.Equal(201, row.MaxTempDeciC);
        Assert.Equal(1235, row.AvgPowerW);
        Assert.Equal(2300, row.MinVoltageDeciV);
        Assert.Equal(3, row.Messages);
    }

    [Fact]
    public void ToRow_PreservesNullOptionalValues()
    {
        var aggregate = new WindowAggregate
        {
            DeviceId = "device-2",
            SiteId = "site-2",
            WindowStart = DateTimeOffset.Parse("2026-03-01T10:15:00Z"),
            EnergyKwh = 0.0004m,
            PowerCount = 0
        };

        var row = RowMapper.ToRow(aggregate);

        Assert.Equal("device-2|202603011015", row.Key);
        Assert.Equal("2026-03-01T10:15:00Z", row.WindowStartUtc);
        Assert.Equal(0L, row.EnergyWh);
        Assert.Null(row.MaxTempDeciC);
        Assert.Null(row.AvgPowerW);
        Assert.Null(row.MinVoltageDeciV);
        Assert.Equal(0, row.Messages);
    }

    [Fact]
    public void Merge_EmptyInputReturnsEmptyList()
    {
        Assert.Empty(RowMapper.Merge([]));
    }

    [Fact]
    public void Merge_KeepsDistinctKeysAndSortsByWindowThenDevice()
    {
        var later = Row("later", "device-a", "2026-03-01T10:15:00Z");
        var sameWindowDeviceB = Row("device-b", "device-b", "2026-03-01T10:00:00Z");
        var sameWindowDeviceA = Row("device-a", "device-a", "2026-03-01T10:00:00Z");
        var rows = new[] { later, sameWindowDeviceB, sameWindowDeviceA };

        var merged = RowMapper.Merge(rows);

        Assert.Equal(
            new[] { "device-a", "device-b", "later" },
            merged.Select(row => row.Key));
        Assert.NotSame(sameWindowDeviceA, merged[0]);
        Assert.Equal(0L, merged[0].EnergyWh);
        Assert.Equal(0, merged[0].Messages);
    }

    [Fact]
    public void Merge_CombinesDuplicatesAndUsesMinMaxAndMessageWeightedPower()
    {
        var rows = new[]
        {
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                energyWh: 100, maxTempDeciC: 210, avgPowerW: 100, minVoltageDeciV: 2300, messages: 2),
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                energyWh: 50, maxTempDeciC: 230, avgPowerW: 101, minVoltageDeciV: 2200, messages: 1),
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                energyWh: 25, maxTempDeciC: 220, minVoltageDeciV: 2250, messages: 3)
        };

        var merged = Assert.Single(RowMapper.Merge(rows));

        Assert.Equal(175L, merged.EnergyWh);
        Assert.Equal(230, merged.MaxTempDeciC);
        Assert.Equal(100, merged.AvgPowerW);
        Assert.Equal(2200, merged.MinVoltageDeciV);
        Assert.Equal(6, merged.Messages);
    }

    [Fact]
    public void Merge_FillsMissingMeasurementsAndKeepsExistingValuesWhenIncomingValuesAreNull()
    {
        var rows = new[]
        {
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                maxTempDeciC: 200, avgPowerW: 500, minVoltageDeciV: 2200, messages: 1),
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                maxTempDeciC: null, minVoltageDeciV: null, messages: 1),
            Row("nulls", "device-2", "2026-03-01T10:00:00Z", messages: 1),
            Row("nulls", "device-2", "2026-03-01T10:00:00Z",
                maxTempDeciC: 210, avgPowerW: 600, minVoltageDeciV: 2150, messages: 1)
        };

        var merged = RowMapper.Merge(rows);

        var existingValues = merged.Single(row => row.Key == "duplicate");
        Assert.Equal(200, existingValues.MaxTempDeciC);
        Assert.Equal(500, existingValues.AvgPowerW);
        Assert.Equal(2200, existingValues.MinVoltageDeciV);

        var filledValues = merged.Single(row => row.Key == "nulls");
        Assert.Equal(210, filledValues.MaxTempDeciC);
        Assert.Equal(600, filledValues.AvgPowerW);
        Assert.Equal(2150, filledValues.MinVoltageDeciV);
    }

    [Fact]
    public void Merge_RoundsWeightedPowerMidpointsAwayFromZero()
    {
        var rows = new[]
        {
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                avgPowerW: 100, messages: 1),
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                avgPowerW: 101, messages: 1)
        };

        var merged = Assert.Single(RowMapper.Merge(rows));

        Assert.Equal(101, merged.AvgPowerW);
    }

    [Fact]
    public void Merge_UsesBothRowsAndTheirMessageCountsForWeightedPower()
    {
        var rows = new[]
        {
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                avgPowerW: 80, messages: 3),
            Row("duplicate", "device-1", "2026-03-01T10:00:00Z",
                avgPowerW: 100, messages: 1)
        };

        var merged = Assert.Single(RowMapper.Merge(rows));

        Assert.Equal(85, merged.AvgPowerW);
        Assert.Equal(4, merged.Messages);
    }

    private static WindowRow Row(
        string key,
        string deviceId,
        string windowStartUtc,
        long energyWh = 0,
        int? maxTempDeciC = null,
        int? avgPowerW = null,
        int? minVoltageDeciV = null,
        int messages = 0) =>
        new()
        {
            Key = key,
            DeviceId = deviceId,
            SiteId = "site-1",
            WindowStartUtc = windowStartUtc,
            EnergyWh = energyWh,
            MaxTempDeciC = maxTempDeciC,
            AvgPowerW = avgPowerW,
            MinVoltageDeciV = minVoltageDeciV,
            Messages = messages
        };
}
