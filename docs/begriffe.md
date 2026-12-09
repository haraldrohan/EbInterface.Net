# Begriffe

Dieselbe Sache heißt im Geschäftsalltag, in ebInterface, in der europäischen Norm EN 16931 und im Modell dieser
Bibliothek oft verschieden. Diese Übersicht ordnet die wichtigsten Begriffe zu. Seit 0.2.0 verwendet das Modell die
Begriffe der EN 16931, auf der ebInterface 7.0 aufbaut; jeder Typ und jede Eigenschaft nennt seine Kennung (BT/BG)
auch in der XML-Doku.

- **ebInterface:** Elementname im XML (Version 6.1; Abweichungen in 4.3 sind vermerkt).
- **EN 16931:** Kennung und englischer Begriff der Norm (Fassung 2026). „–“: keine Entsprechung; „teilweise“: laut
  Vergleich des Arbeitskreises zu ebInterface 7.0 nur teilweise abgedeckt.
- **EbInterface.Net:** Typ oder Eigenschaft im Modell (`EbInterface.Model`) bzw. in der Prüfung
  (`EbInterface.Validation`). Ein Test stellt sicher, dass alle hier genannten Namen existieren.

## Dokument

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Rechnung | `Invoice` (Wurzelelement) | – | `EbInvoice` |
| Rechnungsnummer | `InvoiceNumber` | BT-1 Invoice number | `EbInvoice.InvoiceNumber` |
| Rechnungsdatum | `InvoiceDate` | BT-2 Invoice issue date | `EbInvoice.InvoiceDate` |
| Dokumentart | `@DocumentType` | BT-3 Invoice type code (teilweise) | `EbInvoice.DocumentType` |
| Gutschrift | `@DocumentType="CreditMemo"` | BT-3, Code 381 | `DocumentType.CreditMemo` |
| Schlussrechnung | `@DocumentType="FinalSettlement"` | BT-3 (für 7.0 vorgesehen: Code 877) | `DocumentType.FinalSettlement` |
| Rechnungswährung | `@InvoiceCurrency` | BT-5 Invoice currency code | `EbInvoice.Currency` |
| Bezogenes Dokument, z. B. Vorrechnung | `RelatedDocument` | BG-3 Preceding invoice reference | `EbInvoice.RelatedDocuments` |
| Stornierte Originalrechnung | `CancelledOriginalDocument` | BG-3 | `EbInvoice.CancelledOriginalDocument` |
| Rechnungsvermerk (Freitext) | `Comment` | BT-22 Invoice note (teilweise) | `EbInvoice.Comment` |
| ebInterface-Version | Namespace des Wurzelelements | – | `EbInterfaceVersion`, `EbInvoice.SourceVersion` |

## Beteiligte

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Rechnungssteller, Verkäufer | `Biller` | BG-4 Seller | `Seller`, `EbInvoice.Seller` |
| Rechnungsempfänger, Käufer | `InvoiceRecipient` | BG-7 Buyer | `Buyer`, `EbInvoice.Buyer` |
| Auftraggeber (falls abweichend) | `OrderingParty` | – | `OrderingParty` |
| UID-Nummer | `VATIdentificationNumber` | BT-31 Seller VAT identifier, BT-48 Buyer VAT identifier | `Party.VatIdentificationNumber` |
| Firmenbuchnummer (FN), Firmenbuchgericht (FBG), Firmensitz (FS) | `FurtherIdentification` | BT-30 Seller legal registration identifier (FN) | `Party.FurtherIdentifications`, `FurtherIdentification` |
| Lieferantennummer (beim Empfänger) | `Biller/InvoiceRecipientsBillerID` | – | `Seller.InvoiceRecipientsBillerId` |
| Kundennummer (beim Rechnungssteller) | `InvoiceRecipient/BillersInvoiceRecipientID` | – | `Buyer.BillersInvoiceRecipientId` |
| Buchungskreis | `InvoiceRecipient/AccountingArea` | BT-19 Buyer accounting reference (teilweise) | `Buyer.AccountingArea` |
| Anschrift | `Address` | BG-5 Seller postal address, BG-8 Buyer postal address | `Address`, `Party.Address` |
| Ansprechperson | `Contact` (4.3: in `Address`) | BG-6 Seller contact, BG-9 Buyer contact | `Contact`, `Party.Contact` |
| Postleitzahl, Ort, Ländercode | `ZIP`, `Town`, `Country/@CountryCode` | BT-38, BT-37, BT-40 (Verkäufer) | `Address.Zip`, `Address.Town`, `Address.CountryCode` |

## Auftragsreferenz (e-Rechnung.gv.at)

Für Rechnungen an den Bund und andere öffentliche Empfänger; Formate und Auslegungen in
[Prüfregeln](https://github.com/haraldrohan/EbInterface.Net/blob/main/docs/pruefregeln.md).

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Auftragsreferenz | `InvoiceRecipient/OrderReference/OrderID` | BT-13 Purchase order reference | `Buyer.OrderReference.OrderId` |
| Bestellnummer (Bund) | Auftragsreferenz mit genau zehn Ziffern | BT-13 | `OrderReference.OrderId` |
| Einkäufergruppe (EKG) | Auftragsreferenz mit drei Zeichen, z. B. `Z01` | – | `OrderReference.OrderId` |
| Andere Empfänger (Land, Gemeinde …) | Auftragsreferenz mit `/`, z. B. `L6/…` | – | `OrderReference.OrderId` |
| Bestellpositionsnummer | `ListLineItem/InvoiceRecipientsOrderReference/OrderPositionNumber` | BT-132 Invoice line purchase order line reference | `InvoiceLine.InvoiceRecipientsOrderReference`, `LineOrderReference.OrderPositionNumber` |
| Auftragsreferenz des Rechnungsstellers | `Biller/OrderReference/OrderID` | BT-14 Sales order reference | `Seller.OrderReference` |

## Positionen

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Positionsliste (Zeilengruppe) | `Details/ItemList` | – | `ItemList`, `EbInvoice.ItemLists` |
| Rechnungszeile, Position | `ListLineItem` | BG-25 Invoice line | `InvoiceLine`, `ItemList.InvoiceLines`, `EbInvoice.AllInvoiceLines` |
| Positionsnummer | `PositionNumber` | BT-126 Invoice line identifier (teilweise) | `InvoiceLine.PositionNumber` |
| Bezeichnung | `Description` | BT-153 Item name, BT-154 Item description (teilweise) | `InvoiceLine.Descriptions` |
| Artikelnummer | `ArticleNumber` | BT-155 Seller's, BT-156 Buyer's, BT-157 standard identifier | `ArticleNumber`, `InvoiceLine.ArticleNumbers` |
| Menge | `Quantity` | BT-129 Invoiced quantity | `InvoiceLine.Quantity` |
| Mengeneinheit | `Quantity/@Unit` | BT-130 Unit of measure code (teilweise) | `InvoiceLine.Unit` |
| Einzelpreis (netto) | `UnitPrice` | BT-146 Item net price | `InvoiceLine.UnitPrice` |
| Preiseinheit | `UnitPrice/@BaseQuantity` | BT-149 Item price base quantity | `InvoiceLine.BaseQuantity` |
| Zeilenbetrag (netto) | `LineItemAmount` | BT-131 Invoice line net amount | `InvoiceLine.LineItemAmount` |
| Abschlag, Rabatt | `Reduction`, `ReductionListLineItem` | BG-20 Document level allowances, BG-27 Invoice line allowances | `AllowanceCharge`, `AllowanceChargeKind.Allowance` |
| Aufschlag | `Surcharge`, `SurchargeListLineItem` | BG-21 Document level charges, BG-28 Invoice line charges | `AllowanceCharge`, `AllowanceChargeKind.Charge` |
| Sonstige umsatzsteuerpflichtige Abgabe | `OtherVATableTax`, `OtherVATableTaxListLineItem` | – (als Aufschlag BG-21/BG-28) | `AllowanceChargeKind.OtherVatableTax` |
| Auf- und Abschläge | `ReductionAndSurchargeDetails` | BG-20, BG-21, BG-27, BG-28 | `EbInvoice.AllowancesAndCharges`, `InvoiceLine.AllowancesAndCharges` |
| Betrag nach der Steuer (Below-The-Line), z. B. Pfand | `BelowTheLineItem` (4.3, 6.1) | BG-34 Charges on behalf of a third party | `BelowTheLineItem`, `EbInvoice.BelowTheLineItems` |

## Steuer und Beträge

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Umsatzsteuer je Steuersatz | `Tax/TaxItem` (4.3: `Tax/VAT/VATItem`) | BG-23 VAT breakdown | `VatBreakdown`, `EbInvoice.VatBreakdowns` |
| Steuerbemessungsgrundlage | `TaxableAmount` | BT-116 VAT category taxable amount | `VatBreakdown.TaxableAmount` |
| Steuersatz | `TaxPercent` (4.3: `VATRate`) | BT-119 VAT category rate | `VatBreakdown.TaxPercent`, `InvoiceLine.TaxPercent` |
| Steuerkategorie (UNCL 5305, z. B. „S“) | `TaxPercent/@TaxCategoryCode` | BT-118 VAT category code (teilweise) | `VatBreakdown.TaxCategoryCode`, `InvoiceLine.TaxCategoryCode` |
| Steuerbetrag | `TaxAmount` | BT-117 VAT category tax amount | `VatBreakdown.TaxAmount` |
| Grund der Steuerbefreiung | `TaxItem/Comment` (4.3: `TaxExemption`) | BT-120 VAT exemption reason text | `VatBreakdown.TaxExemptionReason`, `InvoiceLine.TaxExemptionReason` |
| Sonstige Steuer | `OtherTax` | – | `OtherTax`, `EbInvoice.OtherTaxes` |
| Gesamtbetrag (brutto) | `TotalGrossAmount` | BT-112 Invoice total amount with VAT | `EbInvoice.TotalGrossAmount` |
| Bereits bezahlter Betrag | `PrepaidAmount` | BT-113 Paid amount | `EbInvoice.PrepaidAmount` |
| Rundungsbetrag | `RoundingAmount` | BT-114 Rounding amount | `EbInvoice.RoundingAmount` |
| Zahlbetrag | `PayableAmount` | BT-115 Amount due for payment | `EbInvoice.PayableAmount` |

## Zahlung

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Zahlungsart | `PaymentMethod` | BG-16 Payment instructions, BT-81 Payment means type code (teilweise) | `PaymentMethod`, `EbInvoice.PaymentMethod` |
| Überweisung | `UniversalBankTransaction` | BG-17 Credit transfer | `UniversalBankTransaction` |
| Empfängerkonto | `BeneficiaryAccount` | BG-17 | `BankAccount`, `UniversalBankTransaction.BeneficiaryAccounts` |
| IBAN | `IBAN` | BT-84 Payment account identifier | `BankAccount.Iban` |
| BIC | `BIC` | BT-86 Payment service provider identifier | `BankAccount.Bic` |
| Kontoinhaber | `BankAccountOwner` | BT-85 Payment account name | `BankAccount.BankAccountOwner` |
| Zahlungsreferenz | `PaymentReference` | BT-83 Remittance information (teilweise) | `UniversalBankTransaction.PaymentReference` |
| SEPA-Lastschrift | `SEPADirectDebit` | BG-19 Direct debit | `SepaDirectDebit` |
| Mandatsreferenz | `MandateReference` | BT-89 Mandate reference identifier | `SepaDirectDebit.MandateReference` |
| Gläubiger-ID | `CreditorID` | BT-90 Bank assigned creditor identifier | `SepaDirectDebit.CreditorId` |
| Kartenzahlung | `PaymentCard` | BG-18 Payment card information | `PaymentCard` |
| Keine Zahlung (Gutschrift, 0-Euro-Rechnung) | `NoPayment` | – (kein BG-16) | `NoPayment` |
| Zahlungsbedingungen | `PaymentConditions` | BG-33 Payment terms | `PaymentConditions`, `EbInvoice.PaymentConditions` |
| Zahlungsziel, Fälligkeit | `PaymentConditions/DueDate` | BT-9 Payment due date | `PaymentConditions.DueDate` |
| Skonto | `PaymentConditions/Discount` | BG-35 Early payment discount | `Discount`, `PaymentConditions.Discounts` |
| Skontodatum | `Discount/PaymentDate` | BT-170 Discount end date | `Discount.PaymentDate` |

## Lieferung

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Lieferung | `Delivery` | BG-13 Delivery information (Zeile: BG-37) | `DeliveryInformation`, `EbInvoice.DeliveryInformation`, `InvoiceLine.DeliveryInformation` |
| Lieferdatum | `Delivery/Date` | BT-72 Actual delivery date | `DeliveryInformation.Date` |
| Leistungszeitraum | `Delivery/Period/FromDate`, `ToDate` | BT-73, BT-74 Invoicing period start/end | `DeliveryInformation.PeriodFrom`, `DeliveryInformation.PeriodTo` |
| Lieferanschrift | `Delivery/Address` | BG-15 Deliver to address | `DeliveryInformation.Address` |
| Lieferbeschreibung | `Delivery/Description` | – | `DeliveryInformation.Description` |

## Prüfung

| Begriff | ebInterface | EN 16931 | EbInterface.Net |
|---|---|---|---|
| Prüfprofil | – | – | `ValidationProfile`, `ValidationOptions.Profile` |
| Nur der Standard | – | – | `ValidationProfile.Standard` |
| Mit den Regeln von e-Rechnung.gv.at | – | – | `ValidationProfile.ERechnungGvAt` |
| Stichtag (für Fristen wie Zahlungsziel) | – | – | `ValidationOptions.ReferenceDate` |
| Meldung (Fehler oder Warnung) | – | – | `ValidationMessage`, `ValidationMessage.Severity`, `ValidationSeverity.Error`, `ValidationSeverity.Warning` |
| Fehlercode, z. B. `ERB-03` | – | für 7.0 vorgesehen: Kennungen der Norm, z. B. `EN-BR-CO-10` | `ValidationMessage.Code` |
| Prüfergebnis | – | – | `ValidationResult`, `ValidationResult.Messages` |
