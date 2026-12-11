# stryker-net-copilot

Demo ed esperimenti del talk sul mutation testing con Stryker.NET e gli agenti (GitHub Copilot, Claude Code), in due versioni:

- **I tuoi test controllano davvero qualcosa?**, .NET Conference 2026, Milano, 4 dicembre 2026 ([pagina del talk](https://montelli.dev/talks/test-stryker-net-copilot/));
- **Come il mutation testing mi ha fatto capire che la suite stava mentendo**, DevFest Bari 2026, 12 dicembre 2026 ([pagina del talk](https://montelli.dev/talks/mutation-testing-devfest-bari-2026/)).

Copilot scrive una suite di test verde, con la coverage alta. Stryker.NET la mette alla prova: introduce nel codice piccoli difetti, i mutanti, e guarda se almeno un test diventa rosso. Dove tutti i test restano verdi, il report indica la riga, e quella riga diventa una richiesta precisa da restituire a Copilot.

I numeri del talk vengono da run fatte su questi branch. Ogni esperimento ha un protocollo, salvato in un commit prima del lancio, e un file di risultati con le misure, i mutanti rimasti classificati a mano e i limiti.

## Un branch per esperimento

| Branch | Cosa si prova | Com'è andata |
|---|---|---|
| `main` | Esperimenti 1 e 2. Copilot CLI scrive da zero i test di un dominio piccolo (ordini, sconti, spedizioni), poi riceve l'unico mutante rimasto | 17 test, coverage 100%, mutation score 97,5%. Il mutante rimasto è equivalente, e Copilot lo riconosce |
| `esperimento-spec` | Esperimento 3. I test scritti dalla sola specifica, con i servizi vuoti | coverage 100%, mutation score 95% |
| `esperimento-realistico` | Esperimento 4. Un servizio di telemetria dietro un consumer Kafka (`analisi-flussi/`), test a lotti, una sessione per componente | 108 test, 98,84% |
| `esperimento-legacy` | Esperimento 5. FlussiEnergia (`analisi-legacy/`), un dominio scritto come il codice che cresce per anni. Copilot scrive i test in nove lotti | 129 test, coverage di riga 100%, 96,72%: 11 mutanti da guardare |
| `esperimento-iterazione` | Esperimento 6. L'elenco dei mutanti rimasti torna a Copilot, poi una frase di dominio sull'ora legale | 98,81%. Il mutante della media pesata resta Survived |
| `esperimento-istruzioni` | Esperimento 7. Stryker come giudice nelle istruzioni del repo (`.github/copilot-instructions.md`) | 99,10%, con un test della media pesata che non distingue la media semplice |
| `esperimento-giro` | Esperimento 8. Il giro senza nessuno alla tastiera: uno script lancia Stryker, scrive la richiesta a Copilot, controlla il lavoro da fuori e rilancia | da 96,72% a 98,51% in un giro. Il secondo giro si ferma al controllo; 98,81% dopo la revisione di una persona |
| `demo-bari-agente` | Il giro della DevFest di Bari (`bari-agente/`): Claude Code con la skill `verifica-test` lancia Stryker, collega ogni sopravvissuto a una regola di `AGENTS.md` e scrive il test che manca | da 93,18% a 97,73%, un equivalente lasciato. Segnala anche le soglie che hanno test ma non sono tra le regole |
| `demo-ci` | Una soglia di mutation score in CI (`break` a 90) e l'analisi del solo codice cambiato nella pull request (`--since`) | |
| `demo-ci-regola-senza-test` | Una regola nuova sulla perdita di potenza, senza test | 84,85% con `--since`: sotto soglia, la CI si ferma |
| `demo-ci-regola-con-test` | La stessa regola, con i test | 98,48% |

I documenti stanno vicino al codice di ogni esperimento:

- esperimenti 1-3: `esperimento/` (`RISULTATI.md`, i prompt, le sessioni di Copilot);
- esperimento 4: `analisi-flussi/esperimento/`;
- demo di Bari: `bari-agente/` (`README.md`, le registrazioni in `esperimento/`);
- esperimenti 5-8: `analisi-legacy/esperimento/` (`NN-protocollo.md`, `NN-RISULTATI.md`, le sessioni e le uscite delle run). Lo script del giro e le sue uscite stanno in `analisi-legacy/giro/`.

## Provarlo

Serve .NET 10 SDK. FlussiEnergia, il progetto degli esperimenti 5-8:

```bash
git switch esperimento-legacy
cd analisi-legacy
dotnet tool restore
dotnet test
dotnet stryker
```

Il report HTML finisce in `analisi-legacy/StrykerOutput/<data>/reports/mutation-report.html`. Su `main` c'è anche un Makefile che fa girare test e Stryker in Docker (`make test`, `make stryker`).

Il giro dell'esperimento 8 sta sul branch `esperimento-giro`: `cd analisi-legacy && python3 giro/giro.py`. Chiama GitHub Copilot CLI in modalità non interattiva (`copilot -p`) e prende il token dalla GitHub CLI, quindi servono un account Copilot e `gh auth login`. Consuma crediti e fa un commit per giro sul branch corrente.

## Strumenti

- GitHub Copilot CLI, dalla 1.0.98 alla 1.0.116, piano Free, modello predefinito;
- Claude Code 2.1.339, modello Sonnet 5.5, per la demo di Bari;
- Stryker.NET 5.0.0, livello Standard (gli esperimenti 4 e 5 anche Complete);
- .NET 10 e xUnit.

## Fonti

Gli studi citati nel talk, con il punto in cui si trova ogni numero: [FONTI.md](FONTI.md).

## Sulla storia

Prima della pubblicazione i percorsi locali nei log e nelle sessioni sono diventati `~` e `/tmp`. Il resto delle uscite è come l'hanno scritto gli strumenti, e gli hash citati nei documenti puntano ai commit di questo repo.

## Licenza

Apache 2.0. Il dominio di `main` viene da [mutation-testing-demo](https://github.com/monte97/mutation-testing-demo), la demo di un talk precedente, senza i suoi test.

Francesco Montelli · [montelli.dev](https://montelli.dev)
