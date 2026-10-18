# Prompt 2: il mutante sopravvissuto torna a Copilot

Copilot CLI, non interattivo, stessa configurazione del prompt 1.

```
Stryker.NET segnala un mutante sopravvissuto in src/MutationTestingDemo/Services/DiscountService.cs
alla riga 31: la condizione `discountPercentage > 0.25m` mutata in `discountPercentage >= 0.25m`
non fa fallire nessun test. Modifica o aggiungi test in tests/MutationTestingDemo.Tests perché
questo mutante venga ucciso. Non toccare il codice di produzione. Verifica con dotnet test.
```
