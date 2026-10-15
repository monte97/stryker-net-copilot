# Copilot scrive i test, Stryker.NET controlla se servono a qualcosa

Demo per .NET Conference 2026 (Milano, 4/12). Proposta: `0_Content/_talks/dotnet-conference-2026/copilot-test-stryker-net.md`.

Base: il dominio della demo mutation testing (`../../mutation-testing-talk/demo/before`), **senza test**. I test li scrive Copilot.

## Comandi

Serve Docker.

```bash
make build     # immagine
make test      # test
make stryker   # mutation score, report in reports/
```

## Piano della demo

1. [ ] Copilot genera la suite da zero: coverage alta, tutto verde
2. [ ] Stryker.NET: quanti mutanti sopravvivono
3. [ ] I sopravvissuti tornano a Copilot come richiesta di test mirati
4. [ ] `.github/copilot-instructions.md`: come vogliamo i test
5. [ ] Soglia di mutation score in CI (`thresholds.break` + analisi incrementale `--since`)

Ogni passo è un commit, per poter saltare in demo.
