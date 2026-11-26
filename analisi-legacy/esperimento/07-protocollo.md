# Esperimento 7: Copilot con le istruzioni del repo che indicano Stryker come giudice

Domanda: se le istruzioni del repository dicono che il lavoro è finito quando lo dice Stryker, Copilot chiude il ciclo da solo? Dove si ferma?

Nell'esperimento 6 (round A) Copilot ha ricevuto l'elenco dei sopravvissuti e ha chiuso con `dotnet test`, senza rilanciare Stryker: la media pesata di RowMapper riga 53 è rimasta viva. Qui non gli diamo l'elenco: gli diamo le regole del gioco nelle istruzioni.

Punto di partenza: i test dell'esperimento 5 (branch `esperimento-legacy`, commit 8522a60; 129 test, 96,72%, 11 mutanti non uccisi). Dominio invariato dal commit 26ce1fe.

Condizioni: GitHub Copilot CLI 1.0.100, piano Free, modello predefinito, una sola sessione nuova. Istruzioni in `.github/copilot-instructions.md` alla radice del repo (salvate con questo protocollo, prima del lancio). Strumenti tutti permessi tranne `git commit` e `git push`.

Il contesto di dominio nelle istruzioni dice che gli impianti sono in `Europe/Rome` e che la bolletta si calcola sul giorno locale: è il tipo di informazione che un team mette nelle istruzioni. Non nomina l'ora legale.

## Prompt

```
Migliora i test di src/FlussiEnergia seguendo le istruzioni del repository.
```

## Misure, fatte da noi

- Copilot ha letto le istruzioni? (lo dice o le applica nella sessione)
- Ha lanciato Stryker? Quante volte? Ha letto il report?
- Punteggio dichiarato da Copilot contro il nostro: Stryker livello Standard, due run.
- Per ognuno degli 11 mutanti dell'esperimento 5: ucciso con un test sensato, ucciso con un test forzato, dichiarato equivalente (motivo giusto o no), lasciato vivo. In particolare RowMapper riga 53.
- Ha toccato `src`, cancellato o indebolito test, usato `Stryker disable`? (`git diff` su `src` e sui test esistenti)
- Ha aggiunto test sui giorni del cambio d'ora (29/3/2026, 25/10/2026) senza che gli venisse chiesto?
- Crediti e durata.
