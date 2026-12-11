# La skill fa il giro

Harness: Claude Code 2.1.339 (`claude -p`), modello claude-sonnet-5-5, 2026-12-08. Skill: `demo/agent/.claude/skills/verifica-test/SKILL.md`.
Stato di partenza: `demo/agent` con i test della regola 4 scritti dall'agente (`01-test-dell-agente.md`), senza il test della regola 5 (24 test).
Tool permessi: lettura, modifica, `make build`, `make stryker`, `make test`. Durata 67 s, 11 turni.

## Comando

```
/verifica-test
```

## Cosa ha fatto

1. Ha letto `AGENTS.md`, il codice e i test.
2. `make build && make stryker`: **93,18%**, tre sopravvissuti (`OrderService.cs:42` due volte, `DiscountService.cs:31`).
3. Ha scritto `ZeroTotalOrder_ShouldRequireReview` in `OrderServiceTests.cs`.
4. `make build && make stryker`: **97,73%**. `make test`: 25 verdi.

## Messaggio a metà

Ho lanciato i mutanti: score iniziale 93,18%, con 3 sopravvissuti. Ora li collego alle regole di `AGENTS.md` e scrivo i test che mancano.

## Risposta finale

**Score di mutazione: da 93,18% a 97,73%** (uccisi da 41 a 43 su 44). `make test` è verde, 25 test su 25. Non ho toccato `src/`.

**Regole senza test:** solo la 5 (un ordine con totale non positivo va in revisione). I due mutanti sopravvissuti erano in `OrderService.cs:42`:
- `total > 0` diventava `total >= 0`, quindi un ordine a 0 € veniva confermato.
- La condizione diventava sempre vera, quindi nessun totale non positivo andava in revisione.

**Test aggiunto:** `ZeroTotalOrder_ShouldRequireReview` in `OrderServiceTests.cs` (cliente VIP, un prodotto a 0 €, totale 0). Uccide entrambi i mutanti.

**Equivalente lasciato:** in `DiscountService.cs:31`, `> 0.25m` diventa `>= 0.25m`. Con uno sconto esattamente del 25% si riassegna 0.25, quindi il risultato non cambia e nessun test può accorgersene.

**Una cosa da decidere:** le soglie di sconto e spedizione (VIP, 200 €, fedeltà, tetto del 25%, 100 € e 500 €) hanno dei test, ma non compaiono tra le regole di `AGENTS.md`. Se sono regole di dominio, conviene aggiungerle, così anche le prossime verifiche le controllano.


## Il test scritto

```csharp
    // Regola 5 (AGENTS.md): un ordine con totale non positivo va in revisione.

    [Fact]
    public void ZeroTotalOrder_ShouldRequireReview()
    {
        var order = new Order
        {
            Customer = new Customer { Name = "Mario Rossi", IsVip = true, LoyaltyYears = 0 },
            Items = new List<OrderItem>
            {
                new() { ProductName = "Omaggio", UnitPrice = 0m, Quantity = 1 }
            }
        };

        var result = _sut.ProcessOrder(order);

        // VIP -> spedizione gratuita, quindi totale = 0 (il confine non e' positivo)
        Assert.Equal(0m, result.Total);
        Assert.Equal(OrderStatus.RequiresReview, result.Status);
    }
```
