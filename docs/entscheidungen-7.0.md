# Entscheidungen zu ebInterface 7.0

Stand: 19.12.2026. Ergebnis einer Entwurfsrunde vor dem ersten Schemaentwurf von 7.0.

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

Stand der [Issues in ebi7](https://github.com/austriapro/ebi7/issues) am 19.12.2026 (nach Workshop 7 am
17.12.2026); Arbeitsstand, kein Schema. Mit „Befund“ markierte Punkte sind Nachträge zu Beschlüssen (Label
`status:finding`), die der Arbeitskreis im Workshop 8 (Jänner 2027) noch bestätigen muss.

### Positionen und Dokumenttyp

- **Zeilengruppen bleiben** ([#71](https://github.com/austriapro/ebi7/issues/71)): `PositionNumber` wird Pflicht,
  Datentyp `IDType`, eindeutig über alle `ItemList`s (Befund: als `xs:unique` oder Schematron). Für uns: `ItemList`
  bleibt; `InvoiceLine.PositionNumber` wird beim Schreiben von 7.0 Pflicht.
- **Dokumenttyp nach UNTDID 1001** ([#2](https://github.com/austriapro/ebi7/issues/2)): Die eigene Codeliste wird
  durch UNTDID 1001 ersetzt, mit festem Mapping der bisherigen Werte; der Attributname `DocumentType` bleibt.
  Schlussrechnung vorerst als 877. Befund: `SubsequentCredit` → 381, `SubsequentDebit` → 383. Für uns: Das Enum
  `DocumentType` reicht für 7.0 nicht – Umbau mit 7.0 (vor 1.0).
- **Einheit nach UN/ECE Rec 20 + Rec 21** ([#73](https://github.com/austriapro/ebi7/issues/73)), Rec-21-Codes mit
  Präfix `X` (z. B. `XBX`); neues optionales Attribut für einen Anzeigenamen. Für uns: Beim Upgrade von 6.1 gibt es
  keine sichere Übersetzung freier Einheiten – nicht erfinden, sondern `WRT-02`.
- **Bestellbezug auf Positionsebene** ([#74](https://github.com/austriapro/ebi7/issues/74)): `OrderID` wird dort
  optional, wenn `OrderPositionNumber` vorhanden ist; auf Kopfebene bleibt es Pflicht.
- **Leistungszeitraum bleibt** ([#86](https://github.com/austriapro/ebi7/issues/86), [#42](https://github.com/austriapro/ebi7/issues/42)):
  `Date` oder `Period` mit zwei Pflichtdaten, keine Änderung am Modell.

### Adressen und Kennungen

- **Adresszeilen wie in der EN** ([#27](https://github.com/austriapro/ebi7/issues/27), [#34](https://github.com/austriapro/ebi7/issues/34)):
  `Street` und `POBox` werden durch `AddressLine1`–`3` ersetzt; `Town`, `ZIP` und `Country` bleiben Pflicht (CIUS
  AT:NAT). Befund: `AddressLine1` optional wie bisher `Street`. Für uns: größter Umbau in `Address`; beim Upgrade
  von 6.1 `Street` → Zeile 1, `POBox` → nächste freie Zeile (Abbildung erst mit dem Schema festlegen).
- **Land nur als Code** ([#102](https://github.com/austriapro/ebi7/issues/102), Vorschlag, offen): Ländername
  entfällt, ISO-3166-1-alpha-2 verpflichtend; offen, ob `<Country>AT</Country>` oder neues Element `CountryCode`.
  Für uns: Eine 6.1-Rechnung nur mit Ländernamen lässt sich nicht ohne Raten nach 7.0 heben – `WRT-02`.
- **Kennungen mit ISO 6523** ([#24](https://github.com/austriapro/ebi7/issues/24), [#32](https://github.com/austriapro/ebi7/issues/32), [#38](https://github.com/austriapro/ebi7/issues/38)):
  `FurtherIdentification` erhält zusätzlich `@SchemeID` (ISO 6523 ICD). Befund: nicht gegenseitig ausschließend zu
  `@IdentificationType`, mindestens eines muss vorhanden sein.
- **Zahlungsempfänger (BG-10, Payee)** ([#37](https://github.com/austriapro/ebi7/issues/37)): neu; laut TC 434
  bringt das Amendment voraussichtlich auch eine Adresse dafür.

### Referenzen

- **`DocumentReference`** ([#76](https://github.com/austriapro/ebi7/issues/76), [#77](https://github.com/austriapro/ebi7/issues/77), Befund [#8](https://github.com/austriapro/ebi7/issues/8)):
  ein Element für Kopf und Position (0..n) mit Pflichtattribut `@DocumentReferenceType` (eigene Codeliste, z. B.
  `DespatchAdvice`, `ReceivingAdvice`, `Contract`, `TenderOrLot`), Kinder `ReferenceID` und `LineReference`. Auf
  Kopfebene `ReferenceID` Pflicht, `LineReference` verboten, je Typ höchstens einmal.
- **Lieferschein** ([#11](https://github.com/austriapro/ebi7/issues/11), [#78](https://github.com/austriapro/ebi7/issues/78)):
  bleibt `Delivery/DeliveryID` (künftig „Lieferscheinnummer“), neu `Delivery/LineReference` nur auf Positionsebene.
- **Vorausgehende Rechnung je Position (BG-39)** ([#80](https://github.com/austriapro/ebi7/issues/80)–[#84](https://github.com/austriapro/ebi7/issues/84)):
  `RelatedDocument` auch in der Position (0..n); Befund: dort fehlt noch `LineReference`.
- **Käuferreferenz BT-10** ([#7](https://github.com/austriapro/ebi7/issues/7)): neu, 0..n; bei mehr als einer
  Referenz `@SchemeID` nach UNTDID 1153 Pflicht.
- **Objektkennung BT-18/BT-128** ([#13](https://github.com/austriapro/ebi7/issues/13), [#72](https://github.com/austriapro/ebi7/issues/72)):
  neu auf Kopf- und Positionsebene, Befund: Name `InvoicedObjectID`, `@SchemeID` nach UNTDID 1153.
- **Buchungsreferenz BT-19/BT-133** ([#14](https://github.com/austriapro/ebi7/issues/14), [#79](https://github.com/austriapro/ebi7/issues/79)):
  `AccountingArea` wird BT-19, Grenze von 20 Zeichen fällt; Befund: auf Positionsebene ebenfalls `AccountingArea`.

### Beträge, Zu- und Abschläge, Steuern

- **Neues Pflichtelement `DocumentTotals`** ([#59](https://github.com/austriapro/ebi7/issues/59), [#64](https://github.com/austriapro/ebi7/issues/64), [#65](https://github.com/austriapro/ebi7/issues/65), Befund [#15](https://github.com/austriapro/ebi7/issues/15)):
  fasst BT-106 bis BT-115 zusammen (BT-106 und BT-109 Pflicht, BT-107/108/110 optional, BT-111 Pflicht bei
  Fremdwährung), dazu `MinimumPayment`. Bruch gegenüber 6.1. Für uns: neue Summeneigenschaften im Modell; der Writer
  muss sie beim Upgrade berechnen – Ausnahme von „erfindet keine Werte“, als Auslegung dokumentieren.
- **Betrag bei Zu- und Abschlägen** ([#103](https://github.com/austriapro/ebi7/issues/103), Vorschlag, offen):
  `Amount` Pflicht, oder `Amount` bzw. `Percentage` Pflicht mit berechnetem Betrag (Rundung offen).
- **Grundcodes für Zu- und Abschläge** ([#52](https://github.com/austriapro/ebi7/issues/52), [#56](https://github.com/austriapro/ebi7/issues/56), [#87](https://github.com/austriapro/ebi7/issues/87), [#53](https://github.com/austriapro/ebi7/issues/53)):
  über das vorhandene `Classification`; Abschläge UNTDID 5189, Zuschläge UNTDID 7161 (Befund: kein eigenes
  `ReasonCode`).
- **Andere Steuern** ([#57](https://github.com/austriapro/ebi7/issues/57), [#64](https://github.com/austriapro/ebi7/issues/64)):
  `TaxID` mit optionalem Attribut für UNTDID 5153 (Befund: Name `@CodelistID`), auch in `OtherTaxType`. In der EN
  wird `OtherTax` ein Zuschlag auf Belegebene (BG-21) mit Kategorie `O`.
- **Steuerkategorie** ([#50](https://github.com/austriapro/ebi7/issues/50), Befund): `TaxPercent` bleibt Pflicht, bei
  `O` gleich 0. `D`, `F`, `I`, `J` sind Differenzbesteuerung (nicht „befreit“, das ist `E`) – in unserer
  Dokumentation so beibehalten.
- **BT-8 nach UNTDID 2005** ([#6](https://github.com/austriapro/ebi7/issues/6), Befund): Codes 3, 35, 432.

### Zahlung

- **Zahlungsart mit Code nach UNTDID 4461** ([#47](https://github.com/austriapro/ebi7/issues/47)): Die Struktur der
  Zahlungsarten bleibt, je Art sind bestimmte Codes zulässig; neu `CashPayment` (Code 10, nur `Comment`); bei
  `NoPayment` entfällt BG-16. Vorgabecodes bei Umwandlung: `UniversalBankTransaction` → 58 (IBAN im SEPA-Raum)
  sonst 30, `SEPADirectDebit` → 59, `PaymentCard` → 48, `CashPayment` → 10, `OtherPayment` → ZZZ. Für uns: neue
  Unterklasse `CashPayment`, eine Eigenschaft für den Code; dieselben Vorgaben beim Upgrade von 6.1. Offen: wie der
  Code im Schema steht.
