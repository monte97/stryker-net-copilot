# Esperimento minimo Copilot + Stryker.NET: risultati (19/10/2026)

Strumenti: GitHub Copilot CLI 1.0.98, piano Copilot Free, modello predefinito
della CLI (`gpt-6-luna` dalla sessione). Stryker.NET 5.0.0 su .NET 10, livello Standard.
Dominio: la demo del talk mutation testing (OrderService, DiscountService, ShippingService, 119 righe).

## Prompt 1: la suite da zero (`01-prompt.md`)

- 17 test xUnit, 56 secondi, 0,71 crediti AI. Nessun intervento manuale.
- Coverage misurata da noi: 100% righe, 100% branch (20/20), 100% metodi.
- Mutation score: **97,5% (39/40)**, identico su due run (`01-stryker-run1.json`, `01-stryker-run2.json`).
- **Sum -> Max ucciso.** Copilot ha scritto un ordine con due articoli
  (Book 10 x 2, Pen 3,50 x 4): il caso che la suite del progetto reale non aveva.
- Unico sopravvissuto: `discountPercentage > 0.25m` -> `>= 0.25m` in DiscountService riga 31.

## Prompt 2: il sopravvissuto torna a Copilot (`02-prompt.md`)

- Copilot aggiunge un caso al confine del 25% (18 test) e dichiara da solo che il mutante
  è **equivalente**: con valore esattamente 0.25 entrambe le condizioni lasciano 0.25.
  Verificato sul codice: è vero, nessun test può ucciderlo.

## Cosa cambia per il talk

L'ipotesi "Copilot scrive una suite verde che Stryker smonta" non regge su questo dominio:
su 119 righe con il codice visibile, Copilot copre i casi che contano e riconosce il mutante
equivalente. Variabili non ancora provate:
- generazione dalla **specifica** invece che dall'implementazione (il caso reale: agenti
  partiti da una spec, ordini da un articolo);
- un dominio più grande, dove l'agente non vede tutto;
- VS Code agent mode al posto della CLI, e altri modelli.

Non fatti (dipendono dalla scelta dell'arco del talk): `.github/copilot-instructions.md`,
soglia in CI con `--since`.

## Prompt 3: la suite dalla sola specifica (branch `esperimento-spec`)

Servizi svuotati (`NotImplementedException`), `SPEC.md` scritta dal comportamento del codice in
linguaggio di business, senza indicazioni sui casi da testare. Copilot ha letto solo spec, modelli,
interfacce e servizi vuoti (verificato nella sessione `03-sessione.md`; ha eseguito solo
`git status` e `git diff`, che non mostrano l'implementazione).

- 15 test, 57 secondi, 0,7 crediti AI. Con l'implementazione reale: 15 su 15 passano.
- Coverage 100% righe e branch.
- Mutation score: **95% (38/40)**. **Sum -> Max ucciso** anche qui (quattro ordini con più articoli).
- Sopravvissuti: lo stesso mutante equivalente del tetto al 25%, e il messaggio di
  `InvalidOrderException` svuotato (la specifica non fissa il testo del messaggio: corretto non testarlo).

## Conclusione

Su questo dominio Copilot scrive una suite forte sia dal codice sia dalla specifica. Il caso reale
(ordini da un articolo, Sum -> Max sopravvissuto) non si riproduce con un prompt normale.
