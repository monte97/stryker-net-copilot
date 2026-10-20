using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class PowerLossTests
{
    private static readonly DateTimeOffset Start = DateTimeOffset.Parse("2026-03-02T00:00:00Z");

    private static DeviceRules Rules(int powerLossWindows) => new(new Dictionary<DeviceType, RuleSet>
    {
        [DeviceType.Inverter] = new RuleSet
        {
            MaxTempC = decimal.MaxValue, MaxPowerKw = decimal.MaxValue, MinVoltageV = decimal.MinValue,
            SpikeFactor = decimal.MaxValue, BaselineWindows = int.MaxValue, MaxGapWindows = int.MaxValue,
            PowerLossWindows = powerLossWindows
        }
    });

    // Una finestra per potenza media; null = finestra senza letture di potenza.
    private static List<WindowAggregate> Windows(params decimal?[] avgPowerKw) => avgPowerKw
        .Select((p, i) => new WindowAggregate
        {
            DeviceId = "inv-1",
            WindowStart = Start.AddMinutes(15 * i),
            PowerSumKw = p ?? 0m,
            PowerCount = p is null ? 0 : 1
        })
        .ToList();

    [Fact]
    public void SegnalaUnaVoltaSolaQuandoLaSequenzaRaggiungeLaSoglia()
    {
        var windows = Windows(5m, 0m, 0m, 0m, 0m, 0m);

        var anomaly = Assert.Single(Rules(3).Check(DeviceType.Inverter, windows));

        Assert.Equal(AnomalyKind.PowerLoss, anomaly.Kind);
        Assert.Equal(windows[3].WindowStart, anomaly.WindowStart);
        Assert.Equal("potenza a zero da 3 finestre", anomaly.Detail);
    }

    [Fact]
    public void UnaSequenzaPiuCortaDellaSogliaNonBasta()
    {
        Assert.Empty(Rules(3).Check(DeviceType.Inverter, Windows(0m, 0m, 4m, 0m, 0m)));
    }

    [Fact]
    public void FinestreSenzaLettureDiPotenzaNonContanoComeZero()
    {
        Assert.Empty(Rules(2).Check(DeviceType.Inverter, Windows(null, null, null)));
    }

    [Fact]
    public void SogliaZeroSpegneLaRegola()
    {
        Assert.Empty(Rules(0).Check(DeviceType.Inverter, Windows(0m, 0m, 0m)));
    }

    [Fact]
    public void LaSequenzaParteDallaPrimaFinestra()
    {
        var anomaly = Assert.Single(Rules(1).Check(DeviceType.Inverter, Windows(0m, 3m)));

        Assert.Equal(Start, anomaly.WindowStart);
    }

    [Fact]
    public void SegnalaDiNuovoDopoUnaRipresa()
    {
        var found = Rules(2).Check(DeviceType.Inverter, Windows(0m, 0m, 1m, 0m, 0m));

        Assert.Equal(new[] { Start.AddMinutes(15), Start.AddMinutes(60) }, found.Select(a => a.WindowStart));
    }
}
