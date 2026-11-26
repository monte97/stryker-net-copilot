# Esperimento 7: risultati (26/11/2026)

Protocollo in `07-protocollo.md` (commit c175af8, prima del lancio). Istruzioni in `.github/copilot-instructions.md`. Dominio invariato (`git diff 26ce1fe -- src` vuoto). Sessione unica: 4 minuti, 2,87 crediti.

## Numeri

- 129 test diventano 137, tutti verdi. Nessun test esistente cancellato o modificato (`git diff -U0` senza righe tolte), nessun `Stryker disable`, `src` intatto.
- Stryker livello Standard, due run nostre: **99,10%** (uguali). Copilot dichiara 99,10%: coincide.
- Restano 3 mutanti, tutti dichiarati equivalenti da Copilot con il motivo giusto: BatchProcessor 43 (testo di riserva mai raggiunto, NoCoverage), WindowCalc 50 e 61 (`Count >= 0` davanti a una somma). Sono gli stessi 3 della nostra classificazione dell'esperimento 5.

## Il ciclo

- Copilot ha letto le istruzioni e le ha seguite: ha lanciato Stryker **3 volte** (`dotnet tool restore && dotnet stryker`, poi `dotnet stryker`, poi `dotnet test && dotnet stryker`), ha letto `mutation-report.json` con uno script Python, ha scritto i test e ha chiuso riportando punteggio ed equivalenti, come chiesto.
- Nell'esperimento 6 (round A, elenco dei sopravvissuti nel prompt, nessuna istruzione) aveva chiuso con `dotnet test` senza rilanciare Stryker, e la media pesata di RowMapper riga 53 era rimasta viva (98,81%). Qui il giudice lo rilancia lui, e la riga 53 muore.

## Gli 11 mutanti dell'esperimento 5

| Mutante | Esito |
|---|---|
| BatchProcessor 43, testo di riserva | dichiarato equivalente (irraggiungibile), motivo giusto |
| BatchProcessor 105, confine della deduplica | ucciso, test sensato (capacità 1) |
| DeviceRules 70, base a zero | ucciso, test sensato (basi a zero, poi 100) |
| RowMapper 53, media pesata | ucciso: righe da 1 e da **3** messaggi. Ma vedi sotto |
| WindowCalc 50 e 61 | dichiarati equivalenti, motivo giusto |
| WindowCalc 56, 57, 70, 71, temperatura e tensione | uccisi (76 righe nuove in `WindowCalcTests`) |
| WindowCalc 90, ordine di `Drain` | ucciso |

## Due controlli a mano (copie separate del repo)

**1. Il test della media pesata promette più di quello che controlla.** Si chiama `Merge_WeightsPowerByMessageCountInsteadOfUsingSimpleOrEqualWeights`, con potenze 100 (1 messaggio) e 101 (3 messaggi). Pesata: 100,75, arrotondato 101. Media semplice: 100,5, arrotondato (AwayFromZero) 101. Il test non distingue la media semplice, che il nome dice di escludere. Applicando a mano la media semplice, il test nuovo resta verde; la suite fallisce solo per un test vecchio dell'esperimento 5 (`Merge_CombinesDuplicatesAndUsesMinMaxAndMessageWeightedPower`). Il test uccide il mutante di Stryker (dividere per 3), non il bug che il nome annuncia.

**2. Il test sull'ora legale c'è, ma non controlla la bolletta.** Senza che il prompt lo chiedesse, dal contesto delle istruzioni («fuso Europe/Rome, giorno locale») Copilot aggiunge `Build_UsesItalyLocalTimeAcrossDstTransitions` sul 29/3 e il 25/10. Metà delle asserzioni verifica la conversione fatta dal test stesso con `TimeZoneInfo`; il resto controlla che una finestra sola finisca nel giorno giusto. Applicando a mano un bug realistico (fuso fisso a +1, ora solare tutto l'anno, per `Europe/Rome`) **i 137 test restano verdi**. Lo stesso bug sui test dell'esperimento 6 (round B, frase di dominio esplicita nel prompt) fa fallire 3 test: 92 e 100 finestre nei giorni del cambio, e il giorno da 25 ore di `DailyJob`. Stryker non lo vede in nessuno dei due casi: nessun mutante tocca il fuso.

## Lettura

- Con il giudice scritto nelle istruzioni, Copilot chiude il ciclo da solo, in una sessione, e il punteggio dichiarato è vero.
- Il giudice si ferma dove si fermano i mutanti: un test può uccidere il mutante senza controllare la regola che promette (punto 1), e una regola senza mutanti resta fuori (punto 2).
- La conoscenza di dominio nelle istruzioni basta a far scrivere un test sul cambio d'ora, non a farlo scrivere bene. La frase esplicita dell'esperimento 6 aveva prodotto test migliori.
