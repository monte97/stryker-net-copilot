# Esperimento 4: risultati (19/10/2026, 00:19-00:27)

## Numeri

- 8 lotti, 8 sessioni Copilot separate, 4,56 crediti AI in totale, circa 6 minuti.
- 108 test generati, tutti verdi. Il dominio (`src/`) non è stato toccato dall'agente
  (`git diff b915050..HEAD -- src` vuoto).
- Coverage: 98,6% righe, 100% branch. Le righe scoperte sono testi di dettaglio di
  AnomalyDetector e un ramo di SiteReportBuilder.
- Mutation score Stryker.NET 5.0.0: **98,84% (171 su 173)**, identico su due run e anche al
  livello Complete.
- Sopravvissuti, entrambi **equivalenti**:
  - DeviceWindowAggregator riga 34, `>` -> `>=` sul massimo della temperatura: a parità di
    valore si riassegna lo stesso numero;
  - WindowAssigner riga 35, `>` -> `>=` sull'avanzamento del watermark: stesso motivo.
- La somma dell'energia è testata su più messaggi, ma **nessun test ha due letture di energia
  nello stesso messaggio**: ogni messaggio ha al massimo una lettura per metrica. Con questa
  implementazione (un ciclo con `+=`) Stryker non genera un mutante che lo riveli, quindi il
  punteggio resta alto. È lo stesso tipo di dato che mancava nel caso reale (una lettura per
  messaggio): qui non fa danni solo perché il codice non ha un `Sum` da sbagliare.

## Ipotesi del caso reale, verificate qui

- **Contesto parziale, test a lotti**: non basta a degradare la suite su questo dominio.
- **Fixture creata dall'agente e riusata**: non succede. Ogni lotto si scrive i suoi helper
  (`CreateMessage`, `CreateWindow`, `Window`) e sceglie i dati per il componente che ha davanti.
- **Valori tondi**: non pesano sul punteggio; gli arrotondamenti sono uccisi.

## Cosa il mutation testing non vede (osservazione qualitativa)

I test di SiteReportBuilder usano UTC e un fuso fisso a +2 ore, mai `Europe/Rome`: nessun test
attraversa il cambio dell'ora legale (il giorno da 25 ore del 25/10). Il codice lo gestisce
correttamente, ma un difetto lì non sarebbe un mutante: Stryker muta il codice che c'è, non i
casi che nessuno ha pensato. Il 98,84% non dice niente su quel giorno.

## Limiti dell'esperimento

- 484 righe in un solo servizio, contro 20 microservizi del caso reale.
- Il dominio l'ho scritto io: niente bug inseriti, ma anche niente del disordine di un codice
  cresciuto in anni (nomi ambigui, regole sparse, duplicazioni).
- Un solo modello (il predefinito della CLI nell'ottobre 2026), più recente degli agenti del
  caso reale.

## Conclusione

Con un prompt normale, nel 2026 Copilot scrive suite che il mutation testing promuove, anche in
un dominio di flussi Kafka e a lotti. Il caso reale non si riproduce come bug, ma la sua forma sì:
la suite non contiene mai un messaggio con due letture della stessa metrica, e il punteggio non lo
dice perché nessun mutante tocca quel caso. Il valore di Stryker si
sposta: da strumento per smascherare l'assistente a misura per decidere quanto fidarsi, con il
limite dichiarato dei comportamenti che il codice non ha.
