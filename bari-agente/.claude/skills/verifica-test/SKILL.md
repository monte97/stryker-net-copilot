---
name: verifica-test
description: Dopo aver scritto o cambiato dei test, controlla con il mutation testing che ogni regola di AGENTS.md abbia un test che fallisce se la regola si rompe, e scrive i test che mancano.
---

# Verifica dei test

1. Leggi le regole di dominio in `AGENTS.md`.
2. Lancia i mutanti: `make build && make stryker`. Il report JSON è in `reports/reports/mutation-report.json`.
3. Per ogni mutante sopravvissuto: trova la riga e dimmi a quale regola di `AGENTS.md` corrisponde, oppure se è un equivalente (cambia il codice ma non il risultato).
4. Per ogni regola senza un test che si accorge della modifica: scrivi il test che manca in `tests/MutationTestingDemo.Tests`, nel file del servizio.
5. Rilancia `make build && make stryker` e confronta lo score di prima e di dopo.
6. Non toccare il codice di produzione in `src/`.
7. Alla fine, in breve: score prima e dopo, regole senza test, test aggiunti, equivalenti lasciati.
