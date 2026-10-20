# Esperimento 5: risultati (20/10/2026)

Protocollo in `05-protocollo.md`, dominio salvato al commit 26ce1fe e non più modificato
(`git diff 26ce1fe -- src` vuoto dopo i nove lotti). Copilot non ha aggiunto pacchetti: ha scritto
a mano i fake per anagrafica, tariffe, store e orologio.

## Numeri

- 129 test, tutti verdi. Coverage: righe 100%, rami 99,6%.
- Stryker.NET 5.0.0, livello Standard: 96,72% su due run identiche (324 uccisi, 10 sopravvissuti,
  1 senza coverage). Livello Complete: 96,76%, stessi sopravvissuti.
- Crediti Copilot: circa 6 per i nove lotti.

## Il mutante del caso reale, applicato a mano

`energy.Sum()` diventa `energy.Max()` in `WindowCalc.Add`: **la suite lo cattura**
(`WindowCalcTests.Add_NormalizesAndAggregatesAllMetricsAcrossMessages`). Il test mette in un solo
messaggio tre letture di energia in unità diverse (Wh, kWh, MWh) per coprire i rami della
conversione, con valori diversi tra loro: la somma e il massimo non coincidono.

## Sopravvissuti, classificati a mano

| # | Dove | Mutante | Classe |
|---|---|---|---|
| 1 | BatchProcessor 43 | testo di riserva `"errore sconosciuto"` | equivalente: il parser imposta sempre l'errore quando ritorna null |
| 2 | BatchProcessor 105 | `Count > capacità` diventa `>=` | difetto: nessun test guarda il confine esatto della deduplica |
| 3 | DeviceRules 70 | `baseline > 0` diventa `>= 0` | difetto: nessun test con base di riferimento a zero. Con il mutante un inverter, fermo di notte, segnalerebbe un picco ogni mattina |
| 4 | RowMapper 53 | media pesata, `*` diventa `/` | difetto: nei test la seconda riga unita ha sempre un solo messaggio, e moltiplicare o dividere per 1 è uguale |
| 5 | WindowCalc 50 | `energy.Count > 0` diventa `>= 0` | equivalente: la somma di una lista vuota è 0 |
| 6 | WindowCalc 56 | `temps.Max()` diventa `Min()` | difetto: le due temperature nello stesso messaggio sono 32 F e 273,15 K, cioè entrambe 0 °C |
| 7 | WindowCalc 57 | il massimo tra messaggi diventa "vince l'ultimo" | difetto: nei test il secondo messaggio ha sempre la temperatura più alta |
| 8 | WindowCalc 61 | `power.Count > 0` diventa `>= 0` | equivalente |
| 9 | WindowCalc 70 | `volts.Min()` diventa `Max()` | difetto: le due tensioni nello stesso messaggio sono 0,23 kV e 230 V, cioè uguali |
| 10 | WindowCalc 71 | il minimo tra messaggi diventa "vince l'ultimo" | difetto: nei test il secondo messaggio ha sempre la tensione più bassa |
| 11 | WindowCalc 89 | ordine delle finestre restituite da `Drain` invertito | irrilevante per il sistema: `RowMapper.Merge` riordina prima di scrivere |

Equivalenti 3, irrilevante 1, difetti che un test avrebbe dovuto trovare 7.

## Le cinque domande fissate prima

1. Messaggio con due letture della stessa metrica: sì nei test di `WindowCalc`, no nei test del
   parser e di `BatchProcessor` (sempre una lettura per metrica).
2. Unità in minuscolo dello schema 1: sì (`"kwh"`, `" WH "`).
3. Giornata con il cambio d'ora legale nella bolletta: **no**. Tutte le bollette sono in `UTC`, più un
   caso `America/Los_Angeles` in un giorno normale. `Europe/Rome` non compare mai, eppure è il
   fuso di tutti gli impianti. Nessun mutante tocca questo buco: il punteggio non lo vede.
4. Festivo: sì.
5. Messaggio per una finestra già salvata: sì.

## Lettura

- Il buco del caso reale non si ripete sull'energia, ma la sua forma sì, su altre metriche: due
  letture della stessa metrica nello stesso messaggio con **valori uguali**, scelti per verificare
  le conversioni di unità. Il test passa sia con il massimo sia con il minimo. Questa volta il
  mutation testing lo vede (sopravvissuti 6 e 9), perché lì un mutante c'è.
- Tre dei sette difetti (4, 6, 9) hanno la stessa radice del caso reale: dati di test in cui
  l'operazione sbagliata e quella giusta danno lo stesso risultato (un solo messaggio, valori
  uguali).
- Il buco dell'ora legale resta invisibile al punteggio, come nell'esperimento 4.
- Il codice più complesso non ha peggiorato il punteggio (96,7% contro 98,8% dell'esperimento 4):
  la qualità della suite dipende dai dati che l'assistente sceglie, più che dalla complessità.

## Limiti

- Un solo modello, un solo prompt, una run per lotto: l'esito di Copilot può variare.
- Dominio scritto da noi, pensato per somigliare al caso reale; nessun bug inserito apposta.
- La classificazione dei sopravvissuti è nostra.
