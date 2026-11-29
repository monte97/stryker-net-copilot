# Fonti

Gli studi e gli articoli citati nel talk, nelle slide e a voce, con il punto della fonte in cui si trova ogni numero.

## Anthropic, «Migrating our Messages API to Rust»

Lance Martin, Jake Eaton, Arvin Aminpour, Emma Webb, Bharat Mediratta, Ravi Trivedi. Anthropic, 25 novembre 2026. https://www.anthropic.com/research/migrating-api-to-rust

| Nel talk | Dove sta |
|---|---|
| circa il 98% dei test di integrazione passati dal codice nuovo | «How we verified the migration», la parte sui circa 700 test di integrazione |
| ~24% delle richieste reali uguali all'inizio, 6,5% a inizio maggio | «Detecting parity with production», il grafico della corrispondenza |
| 99,6% con il traffico vero in ombra | lo stesso grafico, ultimo punto (nel testo il numero non c'è) |
| più di 100 asserzioni indebolite nei test portati dagli agenti | il controllo dei test portati dagli agenti |
| un agente fa tornare i numeri con una scorciatoia, e un ingegnere la respinge | i giri di verifica, il lavoro sulla ricerca web |

## ImpossibleBench

Ziqian Zhong, Aditi Raghunathan, Nicholas Carlini. «ImpossibleBench: Measuring LLMs' Propensity of Exploiting Test Cases», preprint arXiv, 23 ottobre 2025. https://arxiv.org/abs/2510.20270

| Nel talk | Dove sta |
|---|---|
| con test in contrasto con la specifica, i modelli barano in circa metà dei casi | sezioni 4 (Fig. 3) e 5: GPT-5 54%, o3 49%, Claude Opus 4.1 50% su Conflicting-SWEbench |
| i modi di barare: modificare i test, trattare a parte i casi dei test, uguaglianze che tornano sempre vere | sezione 4 (Fig. 5), esempio in appendice B.2 |

La Fig. 1 a pagina 2 riporta numeri diversi (GPT-5 76%, Opus 4.1 54%) su un'altra variante del benchmark: quelli del talk vengono dalle sezioni 4 e 5.

## Meta, ACH

Christopher Foster, Abhishek Gulati, Mark Harman, Inna Harper, Ke Mao, Jillian Ritchey, Hervé Robert, Shubho Sengupta. «Mutation-Guided LLM-based Test Generation at Meta», arXiv, 22 gennaio 2025, sottomesso a FSE 2025 (Industry). https://arxiv.org/abs/2501.12862

| Nel talk | Dove sta |
|---|---|
| 3 test generati su 4 accettati in code review (73%) | abstract, Tabella 4 |
| 277 dei 571 test che scoprono almeno un mutante non aggiungono coverage di riga | introduzione (contributi), Tabella 8 |

## «All Smoke, No Alarm» (a Milano)

Dipayan Banik, Kowshik Chowdhury, Shazibul Islam Shamim. «All Smoke, No Alarm: Oracle Signals in Agent-Authored Test Code», preprint arXiv, 16 giugno 2026. https://arxiv.org/abs/2606.18168

| Nel talk | Dove sta |
|---|---|
| l'80,2% delle patch di test scritte da agenti ha oracoli deboli o assenti | abstract; RQ1, Fig. 1 |
| 86.156 patch da 33.596 pull request in 2.807 repository, Copilot compreso | abstract (Codex, Copilot, Devin, Cursor, Claude Code) |

## Just e altri, «Are Mutants a Valid Substitute for Real Faults in Software Testing?»

René Just, Darioush Jalali, Laura Inozemtseva, Michael D. Ernst, Reid Holmes, Gordon Fraser. FSE 2014. https://doi.org/10.1145/2635868.2635929

| Nel talk | Dove sta |
|---|---|
| aggiungendo a una suite il test che trova un bug vero, il mutation score sale nel 75% dei casi (362 coppie su 480), la coverage di istruzioni nel 46% (222 su 480) | sezione 3, il confronto fra la suite che passa e quella con il test che fallisce |
| il 73% dei bug veri è accoppiato a un mutante | sezioni 1 (contributi) e 3.1; i casi non accoppiati in 3.2 e Tabella 4 |

## A voce, se qualcuno chiede: Leith

D. J. Leith. «The Quality of Claude AI-authored Python Tests Is Not Weaker Than Human-authored Tests», preprint arXiv, 15 agosto 2026. https://arxiv.org/abs/2608.15188

- Revert del bugfix trovato dai test: 96,6% per i test scritti da Claude, 97,7% Django, 95,4% Pandas (Tabella 2).
- Mutanti scoperti: 58,8% contro 58,3%, solo contro Django e con mutazione guidata dalla coverage (Tabella 4). Con un'altra misura (Tabella 3) i valori sono 53,2%, 48,0% e 45,0%.

## Per cominciare con Stryker.NET

- Documentazione: https://stryker-mutator.io/docs/stryker-net/introduction/
- Microsoft Learn, mutation testing con Stryker.NET: https://learn.microsoft.com/en-us/dotnet/core/testing/mutation-testing
