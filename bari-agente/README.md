# Il giro con l'agente: Stryker trova, il modello indaga

Demo della seconda parte del talk **Come il mutation testing mi ha fatto capire che la suite stava mentendo**, DevFest Bari 2026, 12 dicembre 2026 ([pagina del talk](https://montelli.dev/talks/mutation-testing-devfest-bari-2026/)).

Un dominio piccolo di ordini, sconti e spedizioni, con le regole scritte in `AGENTS.md` e una skill di Claude Code, `verifica-test`, che fa il giro del mutation testing:

1. legge le regole in `AGENTS.md`;
2. lancia Stryker.NET;
3. per ogni mutante sopravvissuto cerca la regola che c'è dietro, oppure lo riconosce come equivalente;
4. scrive il test che manca;
5. rilancia e confronta lo score;
6. non tocca il codice di produzione.

La skill sta in `.claude/skills/verifica-test/SKILL.md`.

## Due commit

- Il primo è il punto di partenza: 24 test verdi, mutation score 93,18%. Tre mutanti sopravvivono: due su `OrderService.cs:42`, dove la regola 5 di `AGENTS.md` (un ordine con totale non positivo va in revisione) non ha un test, e uno su `DiscountService.cs:31`, equivalente.
- Il secondo è il test che la skill ha scritto, `ZeroTotalOrder_ShouldRequireReview`: 25 test verdi, mutation score 97,73%.

## Provarlo

Serve Docker.

```bash
cd bari-agente
make build
make test      # i test, tutti verdi
make stryker   # mutation testing; il report finisce in reports/reports/
```

Per rifare il giro con l'agente: tornare al primo commit di questo branch, aprire Claude Code nella cartella `bari-agente` e scrivere `/verifica-test`. Le risposte di un modello cambiano a ogni esecuzione: quelle registrate stanno in `esperimento/`.

## Le registrazioni

In `esperimento/`, nell'ordine in cui sono state fatte:

| File | Cosa succede |
|---|---|
| `01-test-dell-agente.md` | L'agente scrive i test della regola 4 (soglia di 1.000 €) e segnala che la regola 5 non ha test |
| `02-l-agente-prevede.md` | Un agente in sola lettura risponde regola per regola e indica i mutanti che sopravviverebbero |
| `03-stryker.md` | Stryker conferma i due mutanti previsti e ne trova un terzo, equivalente |
| `04-il-test-che-mancava.md` | Il test della regola 5: da 93,18% a 97,73% |
| `05-la-skill.md` | Lo stesso giro con la skill `verifica-test`: misura, scrive il test, rimisura. Alla fine segnala che le soglie di sconto e spedizione hanno dei test ma non sono tra le regole |

`tentativi/` raccoglie una prova non usata nel talk. Le registrazioni citano `demo/agent`, il nome della cartella nel repo del talk: qui è `bari-agente/`.

## Strumenti

- Claude Code 2.1.339, modello Sonnet 5.5 (registrazione della skill, 8 dicembre 2026);
- Stryker.NET 5.0.0;
- .NET 10 e xUnit.
