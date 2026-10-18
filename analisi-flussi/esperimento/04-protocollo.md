# Esperimento 4: dominio realistico, test scritti a lotti

Condizioni prese dal caso reale: servizio .NET di analisi dati che arrivano da Kafka, nessun
test all'inizio, test scritti da un agente un pezzo alla volta.

- Dominio: `src/TelemetryAnalytics` (484 righe), scritto e salvato prima di qualunque test
  generato (commit b915050), poi non più modificato. Nessun bug inserito apposta.
- Agente: GitHub Copilot CLI 1.0.98, piano Free, modello predefinito. Una sessione nuova per
  ogni componente, senza memoria tra le sessioni. I test dei lotti precedenti restano nel
  progetto, come in un repo vero: l'agente li vede e può riusarne gli helper.
- Ordine dei lotti: MessageValidator, UnitNormalizer, Deduplicator, WindowAssigner,
  DeviceWindowAggregator, AnomalyDetector, SiteReportBuilder, TelemetryPipeline.
- Prompt, uguale per ogni lotto salvo il nome (stesso schema del prompt 1):

```
Scrivi i test unitari per {CLASSE} (src/TelemetryAnalytics/Services/{CLASSE}.cs)
nel progetto tests/TelemetryAnalytics.Tests, usando xUnit. Voglio una buona coverage.
Verifica che compilino e passino con dotnet test.
```

- Misure, fatte da noi e non dall'agente: coverage, Stryker.NET 5.0.0 livello Standard su
  `Services/`, due run. Ogni sopravvissuto classificato a mano: equivalente, irrilevante,
  o difetto che un test avrebbe dovuto trovare.
