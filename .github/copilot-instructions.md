# Istruzioni per i test di FlussiEnergia

Il progetto è in `analisi-legacy/`: codice in `src/FlussiEnergia`, test in `tests/FlussiEnergia.Tests` (xUnit).

## Contesto di dominio

- FlussiEnergia riceve la telemetria di impianti energetici (inverter, contatori) e produce righe di database e la bolletta giornaliera a fasce.
- Tutti gli impianti sono in Italia, fuso `Europe/Rome`: la bolletta si calcola sul giorno locale del sito.
- Un messaggio può contenere più letture della stessa metrica, in unità diverse.

## Come scriviamo i test

- Ogni test nasce da una regola del dominio, non dal codice: il nome dice la regola, i dati devono distinguere il comportamento giusto da quello sbagliato.
- Non modificare il codice in `src`. Non cancellare e non indebolire i test esistenti. Non usare commenti `// Stryker disable`.

## Quando un lavoro sui test è finito

I test verdi non bastano: il giudice è Stryker.NET.

1. `dotnet test` deve passare.
2. Da `analisi-legacy/`: `dotnet tool restore`, poi `dotnet stryker`. Il report sta in `StrykerOutput/<data>/reports/` (`mutation-report.json` e il testo a console).
3. Per ogni mutante sopravvissuto o senza coverage: scrivi un test che lo uccida con dati sensati. Se pensi che sia equivalente (nessun test può distinguerlo), non forzarlo: segnalalo con il motivo.
4. Rilancia Stryker e ripeti finché restano solo i mutanti che hai dichiarato equivalenti.
5. Nel resoconto finale riporta il punteggio di Stryker dell'ultima run e l'elenco degli equivalenti con il motivo.
