# Specifica: elaborazione degli ordini

## Ordine (OrderService.ProcessOrder)

- Un ordine ha un cliente e una lista di articoli. Ogni articolo ha nome del prodotto,
  prezzo unitario e quantità.
- Un ordine senza articoli (lista vuota o assente) non è valido: si lancia
  `InvalidOrderException`.
- Il subtotale è la somma, su tutti gli articoli, di prezzo unitario per quantità.
- Lo sconto lo calcola il servizio sconti (`IDiscountService`) a partire da cliente e subtotale.
- Costo e tipo di spedizione li calcola il servizio spedizioni (`IShippingService`) a partire
  da cliente e subtotale.
- Totale = subtotale - sconto + spedizione.
- Stato: `Confirmed` se il totale è maggiore di zero, altrimenti `RequiresReview`.
- Il risultato riporta subtotale, importo dello sconto, costo e tipo di spedizione, totale e stato.

## Sconti (DiscountService.CalculateDiscount)

L'importo dello sconto è il subtotale per la percentuale di sconto. Le percentuali si sommano:

- cliente VIP: 15%;
- subtotale oltre 200 EUR: 5%;
- cliente fedele da almeno 3 anni: 10%.

La percentuale totale non supera mai il 25%.

## Spedizione (ShippingService.CalculateShipping)

- Cliente VIP: gratuita (`Free`, 0 EUR).
- Altrimenti, subtotale oltre 500 EUR: gratuita (`Free`, 0 EUR).
- Altrimenti, subtotale oltre 100 EUR: `Express`, 7,50 EUR.
- Altrimenti: `Standard`, 5,00 EUR.
