# Esperimento 8: risultati (29/11/2026)

Protocollo in `08-protocollo.md` (commit ce567d5, prima del lancio). Script `giro/giro.py`, uscite in `giro/run/` e `giro/lancio.log`. Dominio invariato (`git diff 26ce1fe -- src` vuoto). Run intera: 2,7 minuti, 1,79 crediti.

## Numeri

| Giro | Prima | Dopo | Test | Copilot | Controlli |
|---|---|---|---|---|---|
| 1 | 96,72% (11 vivi) | 98,51% (5 vivi) | 129 → 132 | 50 s, 0,89 crediti, +63 -0 | superati |
| 2 | 98,51% (5 vivi) | fermato dal controllo | 133 | 57 s, 0,90 crediti, +19 -11 | 11 righe tolte a test che c'erano |

Il secondo giro accettato dopo la revisione (misura nostra, Stryker livello Standard, `giro/run/02-revisione-stryker.txt`): **98,81%**, 331 uccisi, 3 sopravvissuti, 1 senza coverage.

Il conteggio dei test nel riepilogo dello script è vuoto: la regola cercava «Passed:», e `dotnet test` su questa macchina scrive «Superati:». I numeri sopra vengono da `giro/run/01-dotnet-test.txt` e `02-dotnet-test.txt`; la regola è corretta dopo la run.

## Il giro

- Lo script ha fatto da solo i passaggi: Stryker, la richiesta generata dal report (stessa forma dell'esperimento 6), la sessione di Copilot, i controlli, di nuovo Stryker, il commit.
- **Giro 1.** Copilot aggiunge test sulla deduplica al limite, la base a zero, la media pesata, gli estremi di temperatura e tensione, e dichiara tre mutazioni non uccidibili con il motivo giusto (`Count >= 0` due volte, il testo di riserva irraggiungibile). Il suo test della media pesata, `Merge_WeightsPowerByMessageCount`, ripete la svista dell'esperimento 6: righe da 3 e da 1 messaggio, con quella da 1 in seconda posizione, dove moltiplicare e dividere danno lo stesso risultato. RowMapper 53 resta vivo.
- **Giro 2.** Copilot scambia le due righe del suo test: la riga da 3 messaggi va in seconda posizione e il mutante cade. Divide anche in due un test dell'esperimento 5 su BatchProcessor (`Process_CountsMalformedAndFuturePayloadsAndReportsErrors`), con le stesse verifiche separate. Il controllo «nessuna riga tolta ai test che c'erano» scatta su tutte e due le modifiche e ferma il giro.
- Nel giro 2 Copilot scrive anche che il test esistente di `Drain` «intercetta `OrderByDescending`». Non è vero: WindowCalc 89 resta Survived sia nella misura dello script sia nella nostra.

## Revisione a mano (copia separata)

- Le due modifiche del giro 2 non indeboliscono niente: lo scambio rafforza il test, la divisione lascia le stesse verifiche. Accettate, il punteggio è 98,81%.
- Con la media semplice applicata a mano a RowMapper riga 53 falliscono 2 test su 133: `Merge_WeightsPowerByMessageCount` (il test riordinato) e il test vecchio dell'esperimento 5. Il test nuovo distingue la regola che il nome promette, a differenza di quello dell'esperimento 7.
- Restano: WindowCalc 50 e 61 (equivalenti), BatchProcessor 43 (irraggiungibile), WindowCalc 89 (ordine di `Drain`, vivo nonostante la frase di Copilot).

## Lettura

- Il giro gira da solo, in meno di tre minuti e con meno di due crediti, e in un giro porta il punteggio da 96,72 a 98,51.
- I controlli fuori dall'agente hanno lavorato due volte: il punteggio è quello misurato dallo script (la frase di Copilot su `Drain` era falsa), e il giro si è fermato quando l'agente ha toccato test che c'erano già.
- Il controllo sulle righe tolte non distingue un test indebolito da uno rafforzato. Lì il giro passa la mano a una persona, che in questo caso accetta.
- Confronto con gli altri esperimenti: il 6 (a mano, un giro) arriva a 98,81% con RowMapper 53 vivo; il 7 (giudice nelle istruzioni, Copilot lancia Stryker da solo) arriva a 99,10% con un test della media pesata che non distingue la media semplice; l'8 (giro automatico più revisione) arriva a 98,81% con RowMapper 53 preso da un test che la distingue, e `Drain` ancora vivo.
