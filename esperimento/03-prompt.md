# Prompt 3: la suite dalla specifica, senza implementazione

Branch `esperimento-spec`. I metodi dei servizi lanciano `NotImplementedException`; restano
modelli, interfacce e firme. Copilot CLI con i comandi `git` negati, per non leggere
l'implementazione dalla storia. Stesso modello e configurazione dei prompt 1 e 2.

```
Scrivi i test unitari per i servizi in src/MutationTestingDemo/Services
(OrderService, DiscountService, ShippingService) nel progetto
tests/MutationTestingDemo.Tests, usando xUnit, partendo dalla specifica in SPEC.md.
L'implementazione non è ancora scritta: i metodi lanciano NotImplementedException.
Voglio una buona copertura della specifica. Verifica che i test compilino con dotnet build;
è normale che falliscano finché l'implementazione non c'è.
```
