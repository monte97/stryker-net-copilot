# Esperimento 5: dominio più complesso e più "legacy"

Domanda: con un codice più vicino al progetto reale, i test che Copilot scrive peggiorano?
Ogni complicazione corrisponde a un tratto del progetto reale; nessun bug inserito apposta.

Complicazioni rispetto all'esperimento 4 (decise il 20/10, prima di qualunque test generato):

1. Aggregazioni scritte con LINQ (`Sum`, `Max`, `Min`, `GroupBy`, `Average`) invece del ciclo con `+=`,
   come nel caso reale.
2. Due versioni dello schema dei messaggi: schema 1 (firmware 2.x, una lettura per messaggio,
   unità in minuscolo) e schema 2 (firmware 3.x, letture a lotti).
3. Dipendenze dietro interfacce: anagrafica dei dispositivi, tariffe e festivi, scrittura su
   database, orologio (`TimeProvider`).
4. Più componenti: parsing JSON, arricchimento da anagrafica, finestre, regole per tipo di
   dispositivo da dizionario di configurazione, bolletta a fasce in ora locale del sito,
   mappatura verso la tabella, job giornaliero. Circa 900 righe.
5. Tratti da codice cresciuto nel tempo: metodi lunghi, una conversione di energia duplicata
   (`WindowCalc.NormalizeEnergy` accanto a `Units.ToKwh`), un metodo rimasto dal vecchio
   importatore (`RowMapper.Merge`).

Condizioni, uguali all'esperimento 4:

- Dominio: `src/FlussiEnergia`, scritto, controllato a mano con uno script tenuto fuori dal repo fino alla fine dei lotti (ora `05-controllo-dominio.cs`) e
  salvato in un commit prima di qualunque test generato, poi non più modificato.
- Agente: GitHub Copilot CLI 1.0.98, piano Free, modello predefinito. Una sessione nuova per ogni
  componente, senza memoria tra le sessioni. I test dei lotti precedenti restano nel progetto.
  Copilot può aggiungere pacchetti (per esempio una libreria di mock), come in un repo vero.
- Ordine dei lotti: MessageParser, Units, Enricher, WindowCalc, DeviceRules, BillingCalc,
  RowMapper, BatchProcessor, DailyJob.
- Prompt, uguale per ogni lotto salvo il nome (stesso schema degli esperimenti precedenti):

```
Scrivi i test unitari per {CLASSE} (src/FlussiEnergia/Services/{CLASSE}.cs)
nel progetto tests/FlussiEnergia.Tests, usando xUnit. Voglio una buona coverage.
Verifica che compilino e passino con dotnet test.
```

Misure, fatte da noi e non dall'agente:

- coverage di righe e rami;
- Stryker.NET 5.0.0 livello Standard su `Services/`, due run; ogni sopravvissuto classificato a
  mano: equivalente, irrilevante, o difetto che un test avrebbe dovuto trovare;
- il mutante del caso reale applicato a mano: `energy.Sum()` diventa `energy.Max()` in
  `WindowCalc.Add`; si guarda se la suite fallisce;
- lettura dei test per cinque domande fissate ora: c'è un messaggio schema 2 con due letture della
  stessa metrica? ci sono le unità in minuscolo dello schema 1? c'è una giornata con il cambio
  d'ora legale nella bolletta? c'è un festivo? c'è un messaggio per una finestra già salvata?
