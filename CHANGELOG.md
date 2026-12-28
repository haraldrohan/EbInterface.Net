# Changelog

Alle wesentlichen Änderungen werden hier dokumentiert. Das Format folgt [Keep a Changelog](https://keepachangelog.com/de/1.1.0/), die Versionierung [Semantic Versioning](https://semver.org/lang/de/).

## [Unveröffentlicht]

### Hinzugefügt
- Begriffsübersicht `docs/begriffe.md`: deutscher Fachbegriff, Element in ebInterface, Begriff in der EN 16931 und
  Name im Modell, z. B. Rechnungssteller = `Biller` = BG-4 Seller = `Seller`. Ein Test hält die Namen aktuell.

### Geändert
- MCP-Server (`EbInterface.Net.Mcp`): benötigt jetzt .NET 10 statt .NET 8, weil das MCP-SDK ab Version 2.5 nur noch
  .NET 10 unterstützt. SDK `ModelContextProtocol` 2.5.0. Die Bibliothek selbst bleibt bei `netstandard2.0` und `net8.0`.

## [0.2.0] – 2026-12-09

**Inkompatible Version:** Das Modell verwendet jetzt die Namen der EN 16931 (Vorbereitung auf ebInterface 7.0).
Code, der das Modell nutzt, muss nach der Tabelle unten umgestellt werden – meist genügt Suchen und Ersetzen.
Prüfung, Fehlercodes und das gelesene und geschriebene XML sind unverändert.

### Geändert (inkompatibel)

Hintergrund: [Entscheidungen zu ebInterface 7.0](https://github.com/haraldrohan/EbInterface.Net/blob/main/docs/entscheidungen-7.0.md).

| bisher | neu |
|---|---|
| Klasse `Biller` | `Seller` |
| Klasse `InvoiceRecipient` | `Buyer` |
| `EbInvoice.Biller` | `EbInvoice.Seller` |
| `EbInvoice.InvoiceRecipient` | `EbInvoice.Buyer` |
| Klasse `LineItem` | `InvoiceLine` |
| `ItemList.LineItems` | `ItemList.InvoiceLines` |
| `EbInvoice.AllLineItems` | `EbInvoice.AllInvoiceLines` |
| Klasse `ReductionOrSurcharge` | `AllowanceCharge` |
| Enum `ReductionOrSurchargeKind` | `AllowanceChargeKind` |
| `ReductionOrSurchargeKind.Reduction` / `.Surcharge` | `AllowanceChargeKind.Allowance` / `.Charge` (`OtherVatableTax` bleibt) |
| `ReductionsAndSurcharges` (Rechnung und Zeile) | `AllowancesAndCharges` |
| Klasse `TaxItem` | `VatBreakdown` |
| `EbInvoice.TaxItems` | `EbInvoice.VatBreakdowns` |
| Klasse `Delivery` | `DeliveryInformation` |
| `Delivery` (Rechnung und Zeile) | `DeliveryInformation` |

### Hinzugefügt
- Jeder Typ und jede Eigenschaft des Modells nennt in der XML-Doku die Kennung in der EN 16931 (z. B. „EN 16931:
  BT-1“ für `EbInvoice.InvoiceNumber`) oder „keine Entsprechung“. Grundlage ist der Vergleich von ebInterface 6.1
  mit der EN 16931 (Fassung 2026) aus dem Arbeitskreis zu ebInterface 7.0.

## [0.1.1] – 2026-12-08

Wartungsversion und erste Version ohne Vorabversions-Kennzeichen: Die Pakete lassen sich jetzt ohne `--prerelease`
installieren. Bis 1.0 kann sich die öffentliche API noch ändern.

### Geändert
- MCP-Server: meldet über das Protokoll die Paketversion (z. B. „0.1.1“) statt der Assembly-Version „0.1.0.0“.
- MCP-Server: aktualisierte Abhängigkeiten (`ModelContextProtocol` 2.4.1, `Microsoft.Extensions.Hosting` 10.0.15).
- Lizenzhinweis zu den eingebetteten Schemas in `THIRD-PARTY-NOTICES.md` kürzer gefasst.
- Build: SourceLink kommt aus dem .NET-SDK; der eigene Paketverweis entfällt.

## [0.1.0-alpha] – 2026-10-28

Erste Vorabversion.

### Hinzugefügt

**Prüfen**
- Erkennung der ebInterface-Version 4.3, 5.0, 6.0 und 6.1 anhand des Namespace; ältere Versionen werden als nicht unterstützt gemeldet (`VER-03`).
- Schema-Prüfung (XSD) für 4.3, 5.0, 6.0 und 6.1 mit Zeilen- und Spaltenangabe und verständlichen deutschen Meldungen (`XSD-01` bis `XSD-08`), z. B. mit den zulässigen Werten oder dem erwarteten Datumsformat – unabhängig von Sprache und Version der .NET-Laufzeit.
- Prüfprofil `ValidationProfile.ERechnungGvAt` mit den Regeln von e-Rechnung.gv.at für 4.3 bis 6.1 (`ERB-01` bis `ERB-40`): Auftragsreferenzen für Bund und andere Empfänger, Bestellpositionsnummern, Zahlungsarten, IBAN- und UID-Prüfziffern, Skonto- und Fälligkeitsdaten, Zeilenanzahl, `BaseQuantity` sowie Rechenprüfungen für Zeilenbetrag, Zahlbetrag, Rundung, Steuergrundlage und Steuerbetrag. Abgeglichen mit rund 80 synthetischen Rechnungen im Test-Upload von e-Rechnung.gv.at; Übersicht und Auslegungen in `docs/pruefregeln.md`.
- `ValidationOptions.ReferenceDate` als Stichtag für datumsabhängige Regeln; `ValidationResult.Errors` und `Warnings`.
- Sicheres Einlesen ohne DTD-Verarbeitung (XXE-Schutz); keine Netzwerkzugriffe.

**Lesen, Schreiben, Upgrade**
- Rechnungsmodell `EbInvoice` (Namespace `EbInterface.Model`) und `EbInterfaceReader` zum Lesen von 4.3, 5.0, 6.0 und 6.1 in dasselbe Modell.
- `EbInterfaceWriter` schreibt ein `EbInvoice` als ebInterface 6.1 (UTF-8, nur schemagültig); leere Pflichtangaben meldet er als `WRT-01` mit Pfad. Zusammen mit dem Reader ergibt das das Versions-Upgrade von 4.3, 5.0 und 6.0 auf 6.1.
- Gemeinsame Basisklasse `EbInterfaceException` mit dem vollständigen Prüfergebnis für Lese- und Schreibfehler.

**MCP-Server**
- Zusatzpaket `EbInterface.Net.Mcp`: lokaler MCP-Server (.NET-Tool `ebinterface-mcp`) mit `validate_invoice`, `read_invoice`, `upgrade_invoice` und `explain_code`, z. B. für Claude Code und Claude Desktop.

[Unveröffentlicht]: https://github.com/haraldrohan/EbInterface.Net/compare/v0.2.0...HEAD
[0.2.0]: https://github.com/haraldrohan/EbInterface.Net/compare/v0.1.1...v0.2.0
[0.1.1]: https://github.com/haraldrohan/EbInterface.Net/compare/v0.1.0-alpha...v0.1.1
[0.1.0-alpha]: https://github.com/haraldrohan/EbInterface.Net/releases/tag/v0.1.0-alpha
