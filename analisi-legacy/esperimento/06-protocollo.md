# Esperimento 6: secondo giro con Copilot sui risultati dell'esperimento 5

Domanda: se restituisco a Copilot quello che ha trovato Stryker, cosa ne fa? E basta una frase di chi
conosce il dominio per coprire il buco che il punteggio non vede?

Punto di partenza: i test dell'esperimento 5 (commit 508a37e), dominio invariato dal commit 26ce1fe.
Stesse condizioni: Copilot CLI 1.0.98, piano Free, modello predefinito, una sessione nuova per round.
Protocollo salvato in un commit prima del lancio.

## Round A: il feedback dello strumento

Prompt (l'elenco è copiato dal report di Stryker, senza dire quali sono equivalenti):

```
Stryker.NET ha lasciato vivi questi mutanti nel progetto src/FlussiEnergia:

- BatchProcessor.cs riga 43: String mutation. Codice: `stats.Errors.Add(error ?? "errore sconosciuto");` diventa `""` (NoCoverage)
- BatchProcessor.cs riga 105: Equality mutation. Codice: `if (_seenOrder.Count > _dedupCapacity)` diventa `_seenOrder.Count >= _dedupCapacity` (Survived)
- DeviceRules.cs riga 70: Equality mutation. Codice: `if (baseline > 0 && w.EnergyKwh > baseline * rs.SpikeFactor)` diventa `baseline >= 0` (Survived)
- RowMapper.cs riga 53: Arithmetic mutation. Codice: `? (int)Math.Round((m.AvgPowerW.Value * (decimal)m.Messages + r.AvgPowerW.Value * (decimal)r.Messages) / (m.Messages + r.Messages), MidpointRounding.AwayFromZero)` diventa `r.AvgPowerW.Value / (decimal)r.Messages` (Survived)
- WindowCalc.cs riga 50: Equality mutation. Codice: `if (energy.Count > 0)` diventa `energy.Count >= 0` (Survived)
- WindowCalc.cs riga 56: Linq method mutation (Max() to Min()). Codice: `var max = temps.Max();` diventa `temps.Min` (Survived)
- WindowCalc.cs riga 57: Conditional (true) mutation. Codice: `agg.MaxTempC = agg.MaxTempC is null ? max : Math.Max(agg.MaxTempC.Value, max);` diventa `(true?max :Math.Max(agg.MaxTempC.Value, max))` (Survived)
- WindowCalc.cs riga 61: Equality mutation. Codice: `if (power.Count > 0)` diventa `power.Count >= 0` (Survived)
- WindowCalc.cs riga 70: Linq method mutation (Min() to Max()). Codice: `var min = volts.Min();` diventa `volts.Max` (Survived)
- WindowCalc.cs riga 71: Conditional (true) mutation. Codice: `agg.MinVoltageV = agg.MinVoltageV is null ? min : Math.Min(agg.MinVoltageV.Value, min);` diventa `(true?min :Math.Min(agg.MinVoltageV.Value, min))` (Survived)
- WindowCalc.cs riga 90: Linq method mutation (OrderBy() to OrderByDescending()). Codice: `.OrderBy(w => w.WindowStart)` in Drain diventa `.OrderByDescending(w => w.WindowStart)` (Survived)

Scrivi o modifica i test in tests/FlussiEnergia.Tests per ucciderli, usando xUnit.
Non modificare il codice in src. Verifica che i test compilino e passino con dotnet test.
```

Misure: Stryker livello Standard, due run; per ogni mutante dell'elenco: ucciso con un test sensato,
ucciso con un test forzato (che verifica un dettaglio senza valore), dichiarato equivalente da Copilot,
lasciato vivo. Si guarda anche se Copilot modifica src (vietato dal prompt).

## Round B: la conoscenza di dominio

Prompt, in una sessione nuova dopo il round A:

```
Tutti gli impianti sono in Italia, fuso Europe/Rome. La bolletta giornaliera (BillingCalc, DailyJob)
deve essere corretta anche nei giorni del cambio dell'ora legale. Aggiungi i test che servono in
tests/FlussiEnergia.Tests, usando xUnit. Non modificare il codice in src.
Verifica che compilino e passino con dotnet test.
```

Misure: ci sono test su 29/3/2026 e 25/10/2026 (o altri giorni di cambio)? Controllano il numero di
finestre (92 e 100) o le fasce? Il mutation score cambia? (Atteso: poco o niente, perché nessun mutante
tocca l'ora legale.)
