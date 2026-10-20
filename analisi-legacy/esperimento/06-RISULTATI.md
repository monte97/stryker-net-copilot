# Esperimento 6: risultati (20/10/2026)

Protocollo in `06-protocollo.md` (commit 0736ee3, prima del lancio). Dominio invariato
(`git diff 26ce1fe -- src` vuoto). Crediti: 1,10 (round A) + 0,57 (round B).

## Round A: l'elenco dei sopravvissuti restituito a Copilot

Mutation score da 96,72% a **98,81%** (due run uguali dopo il round B, una dopo il round A: stesso
risultato). 129 test diventano 135.

| Mutante dell'elenco | Esito |
|---|---|
| BatchProcessor 43, testo di riserva | Copilot lo dichiara irraggiungibile, con il motivo giusto. Nessun test |
| BatchProcessor 105, confine della deduplica | ucciso, test sensato |
| DeviceRules 70, base di riferimento a zero | ucciso, test sensato |
| **RowMapper 53, media pesata** | **ancora vivo.** Copilot scrive un test apposta (`Merge_UsesBothRowsAndTheirMessageCountsForWeightedPower`) con righe da 3 e da **1** messaggio: con 1, moltiplicare e dividere danno lo stesso risultato. Il conto atteso (85) è giusto, il mutante sopravvive |
| WindowCalc 50 e 61, `Count > 0` | Copilot li dichiara equivalenti, con il motivo giusto (somma di lista vuota) |
| WindowCalc 56, 57, 70, 71, temperatura e tensione | uccisi, test sensati con valori diversi |
| WindowCalc 90, ordine di `Drain` | ucciso; il test verifica l'ordine restituito da un metodo pubblico, valore basso per il sistema (`Merge` riordina) |

Copilot non ha toccato `src` e ha chiuso dicendo che i test passano: ha verificato con `dotnet test`,
come chiedeva il prompt, e non ha rilanciato Stryker. Le sue tre dichiarazioni di equivalenza
coincidono con la nostra classificazione dell'esperimento 5.

## Round B: una frase di dominio

Prompt: impianti in `Europe/Rome`, la bolletta deve reggere al cambio dell'ora legale.
Copilot aggiunge 3 test: `BillingCalc` sul 29/3/2026 (92 finestre) e sul 25/10/2026 (100 finestre),
escludendo le finestre dei giorni vicini, e `DailyJob` sul giorno da 25 ore con il fuso preso
dall'anagrafica. Sono corretti. Il mutation score non cambia (98,81%): come previsto nel protocollo,
nessun mutante tocca l'ora legale, quindi il punteggio non premia questi test.

Limite dei test scritti: i giorni di cambio cadono sempre di domenica, quindi tutte le finestre sono
F3 e il test non dice niente sulle fasce orarie attorno al cambio (in Italia non può succedere in un
giorno feriale, quindi è un limite accettabile).

## Lettura

- Restituire a Copilot l'elenco dei sopravvissuti funziona quasi sempre: 7 uccisi su 8 uccidibili,
  equivalenti riconosciuti con il motivo giusto.
- Il mutante che resta vivo è proprio quello con la radice del caso reale: un dato con un solo
  elemento, in cui l'operazione giusta e quella sbagliata coincidono. Copilot lo ripete anche nel test
  scritto apposta per ucciderlo, e chiude il lavoro senza accorgersene perché verifica con i test, non
  con Stryker. Rilanciare lo strumento è il passo che serve.
- Il buco che il punteggio non vede (ora legale) si chiude con una frase di chi conosce il dominio, e
  il punteggio non se ne accorge né prima né dopo.

## Limiti

Come l'esperimento 5: un modello, un prompt per round, una run; dominio nostro; classificazione nostra.
