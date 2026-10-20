# Copilot CLI Session

> [!NOTE]
> - **Session ID:** `17f48706-31e8-40fb-8fa3-a247eddc8e47`  
> - **Started:** 20/10/2026, 14:23:20  
> - **Duration:** 47s  
> - **Exported:** 20/10/2026, 14:24:08  

---

<sub>1s</sub>

### User

Scrivi i test unitari per Units (src/FlussiEnergia/Services/Units.cs)
nel progetto tests/FlussiEnergia.Tests, usando xUnit. Voglio una buona coverage.
Verifica che compilino e passino con dotnet test.

---

<sub>6s</sub>

### `view`

**view the file at ~/copilot-stryker/analisi-legacy/src/FlussiEnergia/Services/Units.cs.**

~/copilot-stryker/analisi-legacy/src/FlussiEnergia/Services/Units.cs

<details>
<summary>32 lines</summary>

```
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
```

</details>


---

<sub>6s</sub>

### `glob`

**tests/FlussiEnergia.Tests/**/***

"tests/FlussiEnergia.Tests/**/*"

<details>
<summary>115 matches</summary>

```
[glob: 110 path(s) under ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests; grouped by directory]

~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/bin/ (88 path(s))
  Debug/net10.0/.msCoverageSourceRootsMapping_FlussiEnergia.Tests
  Debug/net10.0/CoverletSourceRootsMapping_FlussiEnergia.Tests
  Debug/net10.0/FlussiEnergia.Tests.deps.json
  Debug/net10.0/FlussiEnergia.Tests.dll
  Debug/net10.0/FlussiEnergia.Tests.pdb
  Debug/net10.0/FlussiEnergia.Tests.runtimeconfig.json
  Debug/net10.0/FlussiEnergia.dll
  Debug/net10.0/FlussiEnergia.pdb
  Debug/net10.0/Microsoft.TestPlatform.CommunicationUtilities.dll
  Debug/net10.0/Microsoft.TestPlatform.CoreUtilities.dll
  Debug/net10.0/Microsoft.TestPlatform.CrossPlatEngine.dll
  Debug/net10.0/Microsoft.TestPlatform.PlatformAbstractions.dll
  Debug/net10.0/Microsoft.TestPlatform.Utilities.dll
  Debug/net10.0/Microsoft.VisualStudio.CodeCoverage.Shim.dll
  Debug/net10.0/Microsoft.VisualStudio.TestPlatform.Common.dll
  Debug/net10.0/Microsoft.VisualStudio.TestPlatform.ObjectModel.dll
  Debug/net10.0/Newtonsoft.Json.dll
  Debug/net10.0/cs/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/cs/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/cs/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/cs/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/cs/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/de/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/de/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/de/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/de/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/de/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/es/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/es/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/es/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/es/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/es/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/fr/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/fr/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/fr/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/fr/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/fr/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/it/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/it/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/it/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/it/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/it/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/ja/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/ja/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/ja/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/ja/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/ja/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/ko/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/ko/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/ko/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/ko/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/ko/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/pl/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/pl/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/pl/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/pl/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/pl/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/pt-BR/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/pt-BR/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/pt-BR/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/pt-BR/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/pt-BR/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/ru/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/ru/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/ru/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/ru/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/ru/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/testhost.dll
  Debug/net10.0/tr/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/tr/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/tr/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/tr/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/tr/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/xunit.abstractions.dll
  Debug/net10.0/xunit.assert.dll
  Debug/net10.0/xunit.core.dll
  Debug/net10.0/xunit.execution.dotnet.dll
  Debug/net10.0/xunit.runner.visualstudio.testadapter.dll
  Debug/net10.0/zh-Hans/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/zh-Hans/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/zh-Hans/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/zh-Hans/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/zh-Hans/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll
  Debug/net10.0/zh-Hant/Microsoft.TestPlatform.CommunicationUtilities.resources.dll
  Debug/net10.0/zh-Hant/Microsoft.TestPlatform.CoreUtilities.resources.dll
  Debug/net10.0/zh-Hant/Microsoft.TestPlatform.CrossPlatEngine.resources.dll
  Debug/net10.0/zh-Hant/Microsoft.VisualStudio.TestPlatform.Common.resources.dll
  Debug/net10.0/zh-Hant/Microsoft.VisualStudio.TestPlatform.ObjectModel.resources.dll

~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/obj/ (20 path(s))
  Debug/net10.0/.NETCoreApp,Version=v10.0.AssemblyAttributes.cs
  Debug/net10.0/FlussiEn.405E22B5.Up2Date
  Debug/net10.0/FlussiEnergia.Tests.AssemblyInfo.cs
  Debug/net10.0/FlussiEnergia.Tests.AssemblyInfoInputs.cache
  Debug/net10.0/FlussiEnergia.Tests.GeneratedMSBuildEditorConfig.editorconfig
  Debug/net10.0/FlussiEnergia.Tests.GlobalUsings.g.cs
  Debug/net10.0/FlussiEnergia.Tests.assets.cache
  Debug/net10.0/FlussiEnergia.Tests.csproj.AssemblyReference.cache
  Debug/net10.0/FlussiEnergia.Tests.csproj.CoreCompileInputs.cache
  Debug/net10.0/FlussiEnergia.Tests.csproj.FileListAbsolute.txt
  Debug/net10.0/FlussiEnergia.Tests.dll
  Debug/net10.0/FlussiEnergia.Tests.genruntimeconfig.cache
  Debug/net10.0/FlussiEnergia.Tests.pdb
  Debug/net10.0/ref/FlussiEnergia.Tests.dll
  Debug/net10.0/refint/FlussiEnergia.Tests.dll
  FlussiEnergia.Tests.csproj.nuget.dgspec.json
  FlussiEnergia.Tests.csproj.nuget.g.props
  FlussiEnergia.Tests.csproj.nuget.g.targets
  project.assets.json
  project.nuget.cache

~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/ (2 path(s))
  FlussiEnergia.Tests.csproj
  MessageParserTests.cs

[extensions: .dll=85, .cache=6, .cs=4, .json=4, .pdb=3, .Tests=2, .csproj=1, .props=1]
```

</details>


---

<sub>6s</sub>

### `view`

**view the file at ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/FlussiEnergia.Tests.csproj.**

~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/FlussiEnergia.Tests.csproj

<details>
<summary>20 lines</summary>

```
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" Version="6.0.4" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\FlussiEnergia\FlussiEnergia.csproj" />
  </ItemGroup>

</Project>
```

</details>


---

<sub>6s</sub>

### `bash`

**Check repository changes**

$ git status --short

```
M esperimento/05-lancio.log
?? esperimento/05-02-Units-run.txt
?? esperimento/log/process-1792499000908-95218.log
<shellId: 0 completed with exit code 0>
```


---

<sub>8s</sub>

### `view`

**view the file at ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/MessageParserTests.cs.**

~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/MessageParserTests.cs

<details>
<summary>177 lines</summary>

```
using FlussiEnergia.Models;
using FlussiEnergia.Services;

namespace FlussiEnergia.Tests;

public class MessageParserTests
{
    private readonly MessageParser _parser = new();

    [Theory]
    [InlineData("", "payload vuoto")]
    [InlineData(" \t\n", "payload vuoto")]
    [InlineData("{", "json non valido")]
    [InlineData("[]", "atteso un oggetto")]
    [InlineData("null", "atteso un oggetto")]
    [InlineData("42", "atteso un oggetto")]
    public void Parse_RejectsEmptyMalformedOrNonObjectPayloads(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("\"2\"", "schema non valido")]
    [InlineData("1.5", "schema non valido")]
    [InlineData("3", "schema 3 non supportato")]
    [InlineData("-1", "schema -1 non supportato")]
    public void Parse_RejectsInvalidOrUnsupportedSchemas(string schema, string expectedError)
    {
        var message = _parser.Parse($"{{\"schema\":{schema}}}", out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Fact]
    public void Parse_SchemaOneUsesShortKeysAndDefaultsSchemaVersion()
    {
        const string json = """
            {
              "id": "m-1",
              "dev": "inv-7",
              "ts": "2026-03-01T10:00:00+02:00",
              "metric": " ENERGY ",
              "val": 125.50,
              "unit": "Wh"
            }
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(1, message.SchemaVersion);
        Assert.Equal("m-1", message.MessageId);
        Assert.Equal("inv-7", message.DeviceId);
        Assert.Equal(DateTimeOffset.Parse("2026-03-01T10:00:00+02:00"), message.Timestamp);
        var reading = Assert.Single(message.Readings);
        Assert.Equal(Metric.Energy, reading.Metric);
        Assert.Equal(125.50m, reading.Value);
        Assert.Equal("Wh", reading.Unit);
    }

    [Theory]
    [InlineData("energy", Metric.Energy)]
    [InlineData("e", Metric.Energy)]
    [InlineData("temperature", Metric.Temperature)]
    [InlineData("temp", Metric.Temperature)]
    [InlineData("power", Metric.Power)]
    [InlineData("p", Metric.Power)]
    [InlineData("voltage", Metric.Voltage)]
    [InlineData("v", Metric.Voltage)]
    public void Parse_SchemaOneRecognizesMetricNamesAndAliases(string metric, Metric expectedMetric)
    {
        var json = $$"""
            {"id":"m-1","dev":"inv-7","ts":"2026-03-01T10:00:00Z","metric":"{{metric}}","val":12.5}
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(expectedMetric, Assert.Single(message.Readings).Metric);
    }

    [Fact]
    public void Parse_SchemaTwoReadsAllBatchItems()
    {
        const string json = """
            {
              "schema": 2,
              "messageId": "m-2",
              "deviceId": "inv-7",
              "timestamp": "2026-03-01T10:00:05Z",
              "readings": [
                {"m": "e", "v": 125.5, "u": "Wh"},
                {"m": "temp", "v": 41.2, "u": "C"},
                {"m": "p", "v": 700, "u": "W"},
                {"m": "v", "v": 230, "u": "V"}
              ]
            }
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(2, message.SchemaVersion);
        Assert.Equal("m-2", message.MessageId);
        Assert.Equal("inv-7", message.DeviceId);
        Assert.Equal(DateTimeOffset.Parse("2026-03-01T10:00:05Z"), message.Timestamp);
        Assert.Collection(
            message.Readings,
            reading => AssertReading(reading, Metric.Energy, 125.5m, "Wh"),
            reading => AssertReading(reading, Metric.Temperature, 41.2m, "C"),
            reading => AssertReading(reading, Metric.Power, 700m, "W"),
            reading => AssertReading(reading, Metric.Voltage, 230m, "V"));
    }

    [Fact]
    public void Parse_UsesEmptyUnitWhenUnitIsMissingOrNotAString()
    {
        const string json = """
            {"id":"m-1","dev":"inv-7","ts":"2026-03-01T10:00:00Z","metric":"energy","val":1,"unit":7}
            """;

        var message = _parser.Parse(json, out var error);

        Assert.Null(error);
        Assert.NotNull(message);
        Assert.Equal(string.Empty, Assert.Single(message.Readings).Unit);
    }

    [Theory]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "id messaggio mancante")]
    [InlineData("{\"id\":\"m-1\",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "dispositivo mancante")]
    [InlineData("{\"id\":\" \",\"dev\":\"inv-7\",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "id messaggio mancante")]
    [InlineData("{\"id\":\"m-1\",\"dev\":\" \",\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":1}", "dispositivo mancante")]
    public void Parse_SchemaOneRequiresMessageAndDeviceIds(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":42}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":\"not-a-date\"}", "timestamp mancante o non valido")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"unrecognized\",\"val\":1}", "metrica sconosciuta: 'unrecognized'")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\"}", "valore mancante per energy")]
    [InlineData("{\"ts\":\"2026-03-01T10:00:00Z\",\"metric\":\"energy\",\"val\":\"1\"}", "valore mancante per energy")]
    public void Parse_RejectsInvalidSchemaOneFields(string fields, string expectedError)
    {
        var additionalFields = fields[1..^1];
        var json = "{\"id\":\"m-1\",\"dev\":\"inv-7\"" +
            (additionalFields.Length == 0 ? string.Empty : "," + additionalFields) + "}";

        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{\"schema\":2}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":42}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":\"invalid\"}", "timestamp mancante o non valido")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\"}", "readings mancante")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":null}", "readings mancante")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[]}", "nessuna lettura")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"other\",\"v\":1}]}", "metrica sconosciuta: 'other'")]
    [InlineData("{\"schema\":2,\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"power\"}]}", "valore mancante per power")]
    public void Parse_RejectsInvalidSchemaTwoFields(string fields, string expectedError)
    {
        var json = "{\"messageId\":\"m-2\",\"deviceId\":\"inv-7\"," + fields.TrimStart('{').TrimEnd('}') + "}";

        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    [Theory]
    [InlineData("{\"schema\":2,\"messageId\":\"\",\"deviceId\":\"inv-7\",\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"energy\",\"v\":1}]}",
        "id messaggio mancante")]
    [InlineData("{\"schema\":2,\"messageId\":\"m-2\",\"deviceId\":\" \",\"timestamp\":\"2026-03-01T10:00:00Z\",\"readings\":[{\"m\":\"energy\",\"v\":1}]}",
        "dispositivo mancante")]
    public void Parse_SchemaTwoRequiresMessageAndDeviceIds(string json, string expectedError)
    {
        var message = _parser.Parse(json, out var error);

        Assert.Null(message);
        Assert.Equal(expectedError, error);
    }

    private static void AssertReading(Reading reading, Metric metric, decimal value, string unit)
    {
        Assert.Equal(metric, reading.Metric);
        Assert.Equal(value, reading.Value);
        Assert.Equal(unit, reading.Unit);
    }
}
```

</details>


---

<sub>16s</sub>

### `apply_patch`

<details>
<summary>Arguments</summary>

```json
"*** Begin Patch\n*** Add File: ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/UnitsTests.cs\n+using FlussiEnergia.Services;\n+\n+namespace FlussiEnergia.Tests;\n+\n+public class UnitsTests\n+{\n+    [Theory]\n+    [InlineData(1500, \"Wh\", 1.5)]\n+    [InlineData(1.25, \"kWh\", 1.25)]\n+    [InlineData(1.5, \"MWh\", 1500)]\n+    [InlineData(-500, \"Wh\", -0.5)]\n+    [InlineData(1, \"wh\", null)]\n+    [InlineData(1, \" kWh\", null)]\n+    [InlineData(1, \"\", null)]\n+    public void ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n+        decimal value,\n+        string unit,\n+        decimal? expected)\n+    {\n+        Assert.Equal(expected, Units.ToKwh(value, unit));\n+    }\n+\n+    [Theory]\n+    [InlineData(750, \"W\", 0.75)]\n+    [InlineData(1.25, \"kW\", 1.25)]\n+    [InlineData(-500, \"W\", -0.5)]\n+    [InlineData(1, \"w\", null)]\n+    [InlineData(1, \"MW\", null)]\n+    [InlineData(1, \"\", null)]\n+    public void ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n+        decimal value,\n+        string unit,\n+        decimal? expected)\n+    {\n+        Assert.Equal(expected, Units.ToKw(value, unit));\n+    }\n+\n+    [Theory]\n+    [InlineData(21.5, \"C\", 21.5)]\n+    [InlineData(21.5, \"°C\", 21.5)]\n+    [InlineData(32, \"F\", 0)]\n+    [InlineData(212, \"°F\", 100)]\n+    [InlineData(-40, \"F\", -40)]\n+    [InlineData(273.15, \"K\", 0)]\n+    [InlineData(0, \"K\", -273.15)]\n+    [InlineData(1, \"c\", null)]\n+    [InlineData(1, \"°K\", null)]\n+    [InlineData(1, \"\", null)]\n+    public void ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n+        decimal value,\n+        string unit,\n+        decimal? expected)\n+    {\n+        Assert.Equal(expected, Units.ToCelsius(value, unit));\n+    }\n+\n+    [Theory]\n+    [InlineData(230, \"V\", 230)]\n+    [InlineData(0.4, \"kV\", 400)]\n+    [InlineData(-0.23, \"kV\", -230)]\n+    [InlineData(1, \"v\", null)]\n+    [InlineData(1, \"mV\", null)]\n+    [InlineData(1, \"\", null)]\n+    public void ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n+        decimal value,\n+        string unit,\n+        decimal? expected)\n+    {\n+        Assert.Equal(expected, Units.ToVolt(value, unit));\n+    }\n+}\n*** End Patch"
```

</details>

```
Added 1 file(s): ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/UnitsTests.cs
```


---

<sub>27s</sub>

### `bash`

**Run FlussiEnergia unit tests**

$ dotnet test tests/FlussiEnergia.Tests/FlussiEnergia.Tests.csproj --no-restore

<details>
<summary>159 lines</summary>

```
FlussiEnergia -> ~/copilot-stryker/analisi-legacy/src/FlussiEnergia/bin/Debug/net10.0/FlussiEnergia.dll
  FlussiEnergia.Tests -> ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/bin/Debug/net10.0/FlussiEnergia.Tests.dll
Esecuzione dei test per ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/bin/Debug/net10.0/FlussiEnergia.Tests.dll (.NETCoreApp,Version=v10.0)
Un totale di 1 file di test corrisponde al criterio specificato.
[xUnit.net 00:00:00.18]     FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -0,23, unit: "kV", expected: -230) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 230, unit: "V", expected: 230) [FAIL]
  Non superato FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -0,23, unit: "kV", expected: -230) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 230, unit: "V", expected: 230) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 0,4, unit: "kV", expected: 400) [FAIL]
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 21,5, unit: "C", expected: 21,5) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 0, unit: "K", expected: -273,14999999999998) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 21,5, unit: "°C", expected: 21,5) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 212, unit: "°F", expected: 100) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -40, unit: "F", expected: -40) [FAIL]
  Non superato FlussiEnergia.Tests.UnitsTests.ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 0,4, unit: "kV", expected: 400) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 21,5, unit: "C", expected: 21,5) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 0, unit: "K", expected: -273,14999999999998) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 21,5, unit: "°C", expected: 21,5) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 212, unit: "°F", expected: 100) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -40, unit: "F", expected: -40) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 32, unit: "F", expected: 0) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 273,15, unit: "K", expected: 0) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -500, unit: "Wh", expected: -0,5) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1500, unit: "Wh", expected: 1,5) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,5, unit: "MWh", expected: 1500) [FAIL]
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 32, unit: "F", expected: 0) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 273,15, unit: "K", expected: 0) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -500, unit: "Wh", expected: -0,5) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1500, unit: "Wh", expected: 1,5) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,5, unit: "MWh", expected: 1500) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,25, unit: "kWh", expected: 1,25) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -500, unit: "W", expected: -0,5) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 750, unit: "W", expected: 0,75) [FAIL]
[xUnit.net 00:00:00.19]     FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,25, unit: "kW", expected: 1,25) [FAIL]
  Non superato FlussiEnergia.Tests.UnitsTests.ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,25, unit: "kWh", expected: 1,25) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: -500, unit: "W", expected: -0,5) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 750, unit: "W", expected: 0,75) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
  Non superato FlussiEnergia.Tests.UnitsTests.ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(value: 1,25, unit: "kW", expected: 1,25) [< 1 ms]
  Messaggio di errore:
   System.ArgumentException : Object of type 'System.Double' cannot be converted to type 'System.Nullable`1[System.Decimal]'.
  Analisi dello stack:
     at System.RuntimeType.CheckValue(Object& value, Binder binder, CultureInfo culture, BindingFlags invokeAttr)
   at System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
   at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---

Non superato! - Non superati:    17. Superati:    53. Ignorati:     0. Totale:    70. Durata: 51 ms - FlussiEnergia.Tests.dll (net10.0)
<shellId: 1 completed with exit code 1>
```

</details>


---

<sub>40s</sub>

### `apply_patch`

<details>
<summary>Arguments</summary>

```json
"*** Begin Patch\n*** Update File: ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/UnitsTests.cs\n@@\n public class UnitsTests\n {\n-    [Theory]\n-    [InlineData(1500, \"Wh\", 1.5)]\n-    [InlineData(1.25, \"kWh\", 1.25)]\n-    [InlineData(1.5, \"MWh\", 1500)]\n-    [InlineData(-500, \"Wh\", -0.5)]\n-    [InlineData(1, \"wh\", null)]\n-    [InlineData(1, \" kWh\", null)]\n-    [InlineData(1, \"\", null)]\n+    public static TheoryData<decimal, string, decimal?> KwhCases => new()\n+    {\n+        { 1500m, \"Wh\", 1.5m },\n+        { 1.25m, \"kWh\", 1.25m },\n+        { 1.5m, \"MWh\", 1500m },\n+        { -500m, \"Wh\", -0.5m },\n+        { 1m, \"wh\", null },\n+        { 1m, \" kWh\", null },\n+        { 1m, \"\", null }\n+    };\n+\n+    [Theory]\n+    [MemberData(nameof(KwhCases))]\n     public void ToKwh_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n         decimal value,\n         string unit,\n         decimal? expected)\n     {\n         Assert.Equal(expected, Units.ToKwh(value, unit));\n     }\n \n-    [Theory]\n-    [InlineData(750, \"W\", 0.75)]\n-    [InlineData(1.25, \"kW\", 1.25)]\n-    [InlineData(-500, \"W\", -0.5)]\n-    [InlineData(1, \"w\", null)]\n-    [InlineData(1, \"MW\", null)]\n-    [InlineData(1, \"\", null)]\n+    public static TheoryData<decimal, string, decimal?> KwCases => new()\n+    {\n+        { 750m, \"W\", 0.75m },\n+        { 1.25m, \"kW\", 1.25m },\n+        { -500m, \"W\", -0.5m },\n+        { 1m, \"w\", null },\n+        { 1m, \"MW\", null },\n+        { 1m, \"\", null }\n+    };\n+\n+    [Theory]\n+    [MemberData(nameof(KwCases))]\n     public void ToKw_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n         decimal value,\n         string unit,\n         decimal? expected)\n     {\n         Assert.Equal(expected, Units.ToKw(value, unit));\n     }\n \n-    [Theory]\n-    [InlineData(21.5, \"C\", 21.5)]\n-    [InlineData(21.5, \"°C\", 21.5)]\n-    [InlineData(32, \"F\", 0)]\n-    [InlineData(212, \"°F\", 100)]\n-    [InlineData(-40, \"F\", -40)]\n-    [InlineData(273.15, \"K\", 0)]\n-    [InlineData(0, \"K\", -273.15)]\n-    [InlineData(1, \"c\", null)]\n-    [InlineData(1, \"°K\", null)]\n-    [InlineData(1, \"\", null)]\n+    public static TheoryData<decimal, string, decimal?> CelsiusCases => new()\n+    {\n+        { 21.5m, \"C\", 21.5m },\n+        { 21.5m, \"°C\", 21.5m },\n+        { 32m, \"F\", 0m },\n+        { 212m, \"°F\", 100m },\n+        { -40m, \"F\", -40m },\n+        { 273.15m, \"K\", 0m },\n+        { 0m, \"K\", -273.15m },\n+        { 1m, \"c\", null },\n+        { 1m, \"°K\", null },\n+        { 1m, \"\", null }\n+    };\n+\n+    [Theory]\n+    [MemberData(nameof(CelsiusCases))]\n     public void ToCelsius_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n         decimal value,\n         string unit,\n         decimal? expected)\n     {\n         Assert.Equal(expected, Units.ToCelsius(value, unit));\n     }\n \n-    [Theory]\n-    [InlineData(230, \"V\", 230)]\n-    [InlineData(0.4, \"kV\", 400)]\n-    [InlineData(-0.23, \"kV\", -230)]\n-    [InlineData(1, \"v\", null)]\n-    [InlineData(1, \"mV\", null)]\n-    [InlineData(1, \"\", null)]\n+    public static TheoryData<decimal, string, decimal?> VoltCases => new()\n+    {\n+        { 230m, \"V\", 230m },\n+        { 0.4m, \"kV\", 400m },\n+        { -0.23m, \"kV\", -230m },\n+        { 1m, \"v\", null },\n+        { 1m, \"mV\", null },\n+        { 1m, \"\", null }\n+    };\n+\n+    [Theory]\n+    [MemberData(nameof(VoltCases))]\n     public void ToVolt_ConvertsSupportedUnitsAndReturnsNullForUnknownUnits(\n         decimal value,\n         string unit,\n*** End Patch"
```

</details>

```
Modified 1 file(s): ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/UnitsTests.cs
```


---

<sub>44s</sub>

### `bash`

**Run FlussiEnergia unit tests**

$ dotnet test tests/FlussiEnergia.Tests/FlussiEnergia.Tests.csproj --no-restore

<details>
<summary>6 lines</summary>

```
FlussiEnergia -> ~/copilot-stryker/analisi-legacy/src/FlussiEnergia/bin/Debug/net10.0/FlussiEnergia.dll
  FlussiEnergia.Tests -> ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/bin/Debug/net10.0/FlussiEnergia.Tests.dll
Esecuzione dei test per ~/copilot-stryker/analisi-legacy/tests/FlussiEnergia.Tests/bin/Debug/net10.0/FlussiEnergia.Tests.dll (.NETCoreApp,Version=v10.0)
Un totale di 1 file di test corrisponde al criterio specificato.

Superato!     - Non superati:     0. Superati:    70. Ignorati:     0. Totale:    70. Durata: 66 ms - FlussiEnergia.Tests.dll (net10.0)
<shellId: 2 completed with exit code 0>
```

</details>


---

<sub>47s</sub>

### Copilot

Aggiunti test xUnit per `Units`: coprono tutte le unità supportate, le conversioni (anche valori negativi e zero) e le unità sconosciute per ciascun metodo. `dotnet test tests/FlussiEnergia.Tests/FlussiEnergia.Tests.csproj --no-restore` compila e passa: **70 test superati**.

---

<sub>Generated by [GitHub Copilot CLI](https://github.com/features/copilot/cli)</sub>
