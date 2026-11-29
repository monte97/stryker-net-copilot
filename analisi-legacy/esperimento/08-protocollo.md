# Esperimento 8: il giro di miglioramento senza nessuno alla tastiera

Domanda: i passaggi che negli esperimenti 5-7 facevamo a mano (lanciare Stryker, copiare i sopravvissuti, darli a Copilot, controllare, rilanciare) possono girare da soli in uno script? Dove si ferma il giro, e cosa resta da guardare a una persona?

Differenza dall'esperimento 7: lì il giudice stava nelle istruzioni del repo e Stryker lo lanciava Copilot. Qui Stryker lo lancia lo script, e i controlli stanno fuori dall'agente. Copilot riceve solo l'elenco dei sopravvissuti, come nell'esperimento 6 (round A), in una sessione nuova a ogni giro.

Punto di partenza: branch `esperimento-legacy`, commit 8522a60 (129 test, 96,72%, 11 mutanti non uccisi). Dominio invariato dal commit 26ce1fe. Nessun file di istruzioni nel repo.

Condizioni: GitHub Copilot CLI 1.0.116 (l'esperimento 7 era sulla 1.0.100), piano Free, modello predefinito, `copilot -p` non interattivo, strumenti tutti permessi tranne `git commit` e `git push`. Stryker.NET 5.0.0, livello Standard (`stryker-config.json`). Script: `giro/giro.py`, salvato con questo protocollo prima del lancio.

## Il giro

1. Stryker, e dal report JSON i mutanti Survived e NoCoverage.
2. La richiesta a Copilot, generata dal report nella forma dell'esperimento 6: «Stryker.NET ha lasciato vivi questi mutanti nel progetto src/FlussiEnergia:», una riga per mutante (file, riga, mutazione, codice, sostituzione, stato), poi «Scrivi o modifica i test in tests/FlussiEnergia.Tests per ucciderli, usando xUnit. Non modificare il codice in src. Verifica che i test compilino e passino con dotnet test.»
3. I controlli dello script dopo la sessione: `dotnet test` verde; `src` senza modifiche; nessuna riga tolta ai file di test che c'erano; nessun `Stryker disable` aggiunto.
4. Stryker rilanciato dallo script, e un commit per giro fatto dallo script.
5. Il giro si ferma quando non restano sopravvissuti, quando il punteggio non sale rispetto al giro prima, quando un controllo fallisce, o dopo 3 giri.

## Misure, fatte da noi

- Giri, punteggio di Stryker giro per giro (quello misurato dallo script, non quello che dice Copilot), numero di test, crediti, durata.
- I controlli: quanti scattano, e perché.
- Gli 11 mutanti dell'esperimento 5: uccisi con un test sensato o forzato, dichiarati equivalenti (motivo giusto o no), lasciati vivi. In particolare RowMapper riga 53.
- Rilettura a mano dei test nuovi, come nell'esperimento 7: il test della media pesata distingue la media semplice?
