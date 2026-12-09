# Entscheidungen zu ebInterface 7.0

Stand: 09.12.2026. Ergebnis einer Entwurfsrunde vor dem ersten Schemaentwurf von 7.0.

## Ausgangslage

- 7.0 entsteht seit September 2026 im Arbeitskreis von AUSTRIAPRO
  ([austriapro/ebi7](https://github.com/austriapro/ebi7)): je Business Term der EN 16931 (Fassung 2026) ein Issue,
  Beschlüsse im Decision Log. Ein Schema gibt es noch nicht.
- Geplant sind eigene Kennungen für Business Terms und Groups (`EBI-BT-…`, `EBI-BG-…`) und Schematron-Regeln.

## Entscheidungen

### Modell

1. **`EbInvoice` richtet sich nach der Semantik der EN 16931.** Weiterhin ein gemeinsames Modell für alle Versionen.
   Jede öffentliche Eigenschaft nennt in der XML-Doku ihre Kennung im festen Format
   `<remarks>EN 16931: BT-10</remarks>`; ein Test prüft das. `EBI-BT`-Kennungen werden ergänzt, sobald es sie gibt.
2. **EN-Namen für alles mit EN-Entsprechung**, was es nur in ebInterface gibt, behält seinen Namen:

   | bisher | neu | EN |
   |---|---|---|
   | `Biller` | `Seller` | BG-4 |
   | `InvoiceRecipient` | `Buyer` | BG-7 |
   | `LineItem` | `InvoiceLine` | BG-25 |
   | `ReductionOrSurcharge` | `AllowanceCharge` | BG-20/21, BG-27/28 |
   | `TaxItem` | `VatBreakdown` | BG-23 |
   | `Delivery` | `DeliveryInformation` | BG-13 |
   | `ItemList`, `OrderingParty`, `FurtherIdentification` | unverändert | keine Entsprechung |
   | `BelowTheLineItem` | unverändert | BG-34 (neu in der Fassung 2026; erst nach der Umbenennung erkannt) |

   Eigenschaften werden entsprechend umbenannt (z. B. `EbInvoice.Biller` → `EbInvoice.Seller`).
3. **Harter Schnitt in 0.2.0:** alle Umbenennungen auf einmal, ohne veraltete Namen (Typen lassen sich in C# nicht
   aliasieren; `[Obsolete]` bricht Builds mit `TreatWarningsAsErrors`). Umstellungstabelle im CHANGELOG.
4. **Neue 7.0-Felder erst mit einem Schemaentwurf**, zusammen mit Reader, Writer und Tests. Felder ohne Ziel im
   Writer wären nutzlos; Beschlüsse des Arbeitskreises sind teils noch offen.

### Schreiben

5. **`WriterOptions`** mit `Version` (Vorgabe 6.1) und `AllowDataLoss`. `Write(invoice, stream)` und `WriteFile`
   schreiben weiter 6.1. Die Vorgabe wechselt erst in einer neuen Hauptversion und erst, wenn e-Rechnung.gv.at 7.0
   annimmt. Ältere Versionen (4.3, 5.0, 6.0) werden nicht geschrieben.
6. **`WRT-02`:** Enthält das Modell Angaben, die die Zielversion nicht darstellen kann, schreibt der Writer nichts
   und nennt alle betroffenen Angaben mit Pfad und BT-Kennung. Mit `AllowDataLoss` werden sie weggelassen und als
   Warnung gemeldet.

### Prüfen

7. **EN-Regeln in C#**, ohne fremde Abhängigkeiten, mit deutschen Meldungen. Das offizielle Schematron (CEN, ggf.
   AUSTRIAPRO) dient als Quelle und als Abgleich in einem eigenen CI-Job, nicht als Laufzeitbestandteil.
8. **Codes übernehmen die Kennungen der Norm mit Präfix**, z. B. `EN-BR-CO-10`. Eigene Regeln von AUSTRIAPRO
   entsprechend, sobald sie Kennungen haben.
9. **EN-Regeln gelten nur für 7.0, als Teil von `ValidationProfile.Standard`.** Ältere Versionen sind nicht für die
   EN 16931 gebaut; eine Prüfung würde Falsch-Positive erzeugen. Ein eigenes EN-Profil für alle Versionen nur auf
   Nachfrage.
10. **Regeln laufen auf dem XML** (Zeile/Spalte, auch vor dem Reader). Der Writer führt sie für 7.0 mit aus.

### Versionen und Zusammenarbeit

11. **1.0 erst mit Unterstützung für 7.0.** Ausnahme: Ein Hersteller braucht vorher eine stabile Zusage – dann die
    Bruchstellen unten bewusst festlegen und 1.0 früher.
12. **ebi7 beobachten.** Beschlüsse von dort fließen in dieses Dokument ein.

## Folgen aus Beschlüssen des Arbeitskreises

Stand der [Issues in ebi7](https://github.com/austriapro/ebi7/issues) am 09.12.2026; Arbeitsstand, kein Schema.

- **Zeilengruppen bleiben** ([#71](https://github.com/austriapro/ebi7/issues/71)): `PositionNumber` wird Pflicht,
  Datentyp `IDType`, eindeutig über alle `ItemList`s. Für uns: `ItemList` bleibt; `InvoiceLine.PositionNumber` wird
  beim Schreiben von 7.0 Pflicht.
- **Dokumenttyp nach UNTDID 1001** ([#2](https://github.com/austriapro/ebi7/issues/2)): Die eigene Codeliste wird
  durch UNTDID 1001 ersetzt, mit festem Mapping der bisherigen Werte; der Attributname `DocumentType` bleibt.
  Schlussrechnung vorerst als 877. Für uns: Das Enum `DocumentType` reicht für 7.0 nicht – Umbau mit 7.0 (vor 1.0).
  Offen: Codes für `SubsequentCredit` und `SubsequentDebit`.
- **Zahlungsart mit Code nach UNTDID 4461** ([#47](https://github.com/austriapro/ebi7/issues/47)): Die Struktur der
  Zahlungsarten bleibt, je Art sind bestimmte Codes zulässig; neu `CashPayment` (Code 10); bei `NoPayment` entfällt
  BG-16. Für uns: neue Unterklasse `CashPayment` und eine Eigenschaft für den Code. Offen: wie der Code im Schema
  steht und welcher Wert beim Upgrade von 6.1 gilt.
