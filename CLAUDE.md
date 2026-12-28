# CLAUDE.md – Projektkontext für EbInterface.Net

## Worum es geht

Unabhängige Open-Source-Bibliothek (MIT) für den österreichischen E-Rechnungsstandard **ebInterface** auf .NET:
lesen, schreiben und prüfen – inklusive der Sonderregeln von e-Rechnung.gv.at – und ebInterface 7.0, sobald es
erscheint (formales Syntax-Binding an EN 16931; seit 09/2026 in Workshops des Arbeitskreises, Schema noch offen).

**Zielgruppe:** österreichische Softwarehersteller mit .NET-Produkten (ERP, Buchhaltung, Warenwirtschaft,
Hausverwaltung), Anbieter von Zusatzmodulen, Integratoren. Nicht Endanwender.

**Kernnutzen:** Hersteller müssen Format, Bundesregeln und Versionswechsel nicht selbst pflegen.

Private Hintergrundnotizen (nur lokal, nicht im Repository): @~/.claude/ebinterface-hintergrund.md

## Feste Entscheidungen

- **Namen:** Repository und NuGet-Paket `EbInterface.Net`; Namespace `EbInterface` (ohne `.Net`). Unterbereiche
  z. B. `EbInterface.Validation`. Keine Klasse darf `EbInterface` heißen; die zentrale Modellklasse heißt `EbInvoice`.
- **Pakete:** `EbInterface.Net` ohne Abhängigkeiten, dazu `EbInterface.Net.Mcp` (siehe unten). Weitere Pakete nur,
  wenn ein Teil fremde Abhängigkeiten braucht (geplant: `EbInterface.Net.EInvoicing`, Adapter zu
  International.EInvoicing). Kein `.Core`-Paket.
- **Zielframeworks:** `netstandard2.0` und `net8.0`. netstandard2.0 ist Pflicht (.NET Framework 4.x, oft VB.NET).
  Keine APIs/Sprachfeatures, die dort fehlen (kein `record`, kein `init`, keine Default-Interface-Methoden).
- **Schemas:** Git-Submodule `external/ebinterface-standards` (austriapro/ebinterface-standards) auf festem Commit,
  beim Build als Ressourcen eingebettet (`EbInterface.Schemas.<ver>.Invoice.xsd`). **Niemals** zur Laufzeit aus dem
  Netz laden. Submodule-Update = bewusster Schritt mit CHANGELOG-Eintrag und neuem Commit in `THIRD-PARTY-NOTICES.md`.
- **Keine Netzwerkzugriffe** in der Bibliothek. Rechnungsdaten verlassen nie das System des Nutzers.
- **Sicheres XML:** immer über `Internal.XmlSettings.CreateSecureReaderSettings` lesen (keine DTD, kein XmlResolver).
  Einzige Ausnahme: `CreateTrustedSchemaReaderSettings` (DTD wird übersprungen) für das mitgelieferte, unveränderte
  W3C-xmldsig-Schema – niemals für Eingabedokumente.
- **Prüfprofile:** `ValidationProfile.Standard` (Vorgabe) prüft nur den ebInterface-Standard, weil viele Rechnungen
  an Unternehmen gehen und dort die Bundesregeln nicht gelten. `ValidationProfile.ERechnungGvAt` schaltet die
  Regeln von e-Rechnung.gv.at zu.
- **Falsch-Positive vermeiden:** Wo eine Quelle Spielraum lässt, so prüfen, dass gültige Rechnungen nicht abgelehnt
  werden; die Auslegung in `docs/pruefregeln.md` dokumentieren. „Wird ignoriert / nicht ausgewertet“ ist nie ein
  Fehler, höchstens eine Warnung.

## Prüfstufen

Eine Stufe läuft nur, wenn die vorige ohne Fehler bestanden wurde:

1. **XML** – wohlgeformt? (`XML-xx`)
2. **Version** – `Invoice` in bekanntem Namespace? (`VER-xx`)
3. **Schema** – XSD der erkannten Version (`XSD-xx`); vorhanden für 4.3/5.0/6.0/6.1. Eigener Durchlauf mit
   `XmlSchemaValidator` (`Internal/SchemaCheck`), damit die Meldungen deutsch und laufzeitunabhängig sind –
   .NET-Meldungstexte nie parsen (unter .NET Framework mit Sprachpaket sind sie bereits deutsch)
4. **e-Rechnung.gv.at** – nur im Profil `ERechnungGvAt` (`ERB-xx`); Regeln für 4.3–6.1. In 4.3 sind
   Attribute qualifiziert (`eb:DocumentType`) – Attributnamen immer über `Context.Attr` bilden
5. später: EN-16931-Regeln, nur für 7.0 und als Teil von `Standard`; in C#, Codes mit den Kennungen der Norm
   (`EN-BR-CO-10`); auf dem XML

Fehlercodes sind **stabil**: ein Code je Regel, nach Veröffentlichung keine Bedeutungsänderung, keine Wiederverwendung.
Meldungen auf **Deutsch**, verständlich, mit Hinweis zur Behebung, mit Zeile/Spalte wo möglich.

**Modell:** ein gemeinsames Rechnungsmodell `EbInvoice` (Namespace `EbInterface.Model`) für alle Versionen – keine
generierten Klassen je Schema-Version. `Internal/InvoiceMapper` übersetzt direkt aus dem XML (5.0–6.1 haben dieselben
Elementnamen; 4.3 weicht bei Steuer `VATRate`/`TaxExemption`/`VAT/VATItem`, Kontakt in der Adresse und qualifizierten
Attributen ab). Der Reader liest nur schemagültige Dokumente. Klassen mit `get; set;` und vorbelegten Listen
(netstandard2.0, VB.NET). Versions-Upgrade = einlesen ins Modell, ausgeben in neuer Version. `Internal/InvoiceWriter61` schreibt in
Schemareihenfolge, erfindet keine Werte (Ausnahme beim Upgrade: Steuerkategorie S/E, Sprachcode) und
`EbInterfaceWriter` gibt nur schemagültiges XML aus; leere Pflichtwerte und `default(DateTime)` meldet er als `WRT-01`
(das Schema lässt leere Texte zu). `Party` und `PaymentMethod` haben interne Konstruktoren – keine fremden Ableitungen.

**Ausrichtung für 7.0** (vollständig in `docs/entscheidungen-7.0.md`, vor Arbeit am Modell lesen): Das Modell folgt der Semantik der EN 16931 –
EN-Namen, wo es eine Entsprechung gibt (`Seller`, `Buyer`, `InvoiceLine` …), BT/BG-Kennung in der XML-Doku als
`<remarks>EN 16931: BT-xx</remarks>`. Neue Felder erst mit Schemaentwurf. Writer: `WriterOptions.Version` (Vorgabe 6.1),
nicht darstellbare Angaben → `WRT-02`, außer mit `AllowDataLoss`. 1.0 erst mit 7.0.

## Regeln von e-Rechnung.gv.at

Vollständige, umgesetzte Regelliste mit Codes, Auslegungen und Abgleich mit dem Portal: `docs/pruefregeln.md` –
vor jeder Arbeit an Regeln oder Fehlercodes lesen. Abgleich mit dem Test-Upload: Skill `test-upload`.

Grundsätze dazu:

- Primärquelle ist https://www.erechnung.gv.at/erb/tec_formats_ebinterface – je Version ein eigener Reiter (4.3, 5.0,
  6.0, 6.1) mit kleinen Unterschieden. Vor jeder Änderung gegen die Seite abgleichen und das Datum in
  `docs/pruefregeln.md` aktualisieren.
- Die Art des Empfängers ergibt sich allein aus dem Format der Auftragsreferenz
  (https://www.erechnung.gv.at/go/orderref_fedgov, https://www.erechnung.gv.at/go/orderref_others).
  „Alphanumerisch“ schließt Umlaute ein (`\p{L}\p{N}`, z. B. EKG „63Ü“). Maßgeblich ist die aktuelle Seite; ältere
  Implementierungen nennen teils abweichende Längen.
- Ob Bestellnummer, EKG oder Lieferantennummer existieren, ist offline nicht prüfbar (das Portal prüft EKGs und
  andere Empfänger samt interner Referenz empfängerspezifisch). Unbekannte EKGs nie als Fehler werten. Lieferantennummer nur auf Vorhandensein prüfen (Beispiele zeigen 8 und 10 Stellen).
- Akzeptierte Versionen: 4.3, 5.0, 6.0, 6.1. 4.0–4.2 seit April 2022 nicht mehr, 3.x seit Jänner 2016 nicht mehr.

## Quellen

- **Schemas & Beispiele (AUSTRIAPRO):** `external/ebinterface-standards/schemas/ebInterface<ver>/`. 4.3 importiert
  `ebInterfaceExtension.xsd`, `ext/ebInterfaceExtension_SV.xsd` und das W3C-xmldsig-Schema per URL. Das xmldsig-Schema
  liegt byte-genau unter `src/EbInterface.Net/Schemas/w3c/` (W3C Software License, Text in THIRD-PARTY-NOTICES.md,
  `.gitattributes` verhindert Zeilenende-Umwandlung); alle importierten Schemas werden vorab in dasselbe
  `XmlSchemaSet` geladen. 5.0/6.0/6.1 sind in sich geschlossen.
- **Bund-Schemas** (https://www.erechnung.gv.at/files/xsd/ebinterface-6.1-bund.xsd, ebenso 6.0, 5.0, 4.3):
  **nur Referenz, nicht einbetten, nicht committen** („Copyright BRZ GmbH – All rights reserved“). Lokal mit dem
  Original vergleichen; die `[CHANGE]`-Stellen sind als eigene C#-Regeln umgesetzt.
- **Bund-Beispiele** (https://www.erechnung.gv.at/files/xml/example-ebi61.xml, ebenso ebi60, ebi50, ebi43,
  ebi43-finalsettlement): **nur Referenz, nicht committen.** Eigene Testdaten nach diesem Vorbild unter
  `tests/EbInterface.Net.Tests/TestData/<ver>/`.
- **Einkäufergruppen-Liste** (https://www.erechnung.gv.at/go/ekgrlist-excel): **nur Referenz, nicht einbetten**
  (Lizenz ungeklärt, ändert sich).
- **Endgültiger Test:** Test-Upload von e-Rechnung.gv.at – Ablauf und Regeln im Skill `test-upload`.
- **Referenzimplementierung .NET (archiviert, MIT, (c) 2015 AUSTRIAPRO):**
  https://github.com/austriapro/ebinterface-word-plugin – u. a. `ebIModels/Models/erbInvoiceValidation.cs`,
  `ebIValidation/Validation/*` (IBAN, BIC, UID, GLN). Deckt 4.0–5.0 ab. **Neu schreiben, nicht forken.** Wo Code oder
  Logik übernommen wird: Herkunft im Code vermerken, MIT-Hinweis beibehalten (siehe THIRD-PARTY-NOTICES.md).
- **Java-Referenz:** https://github.com/phax/ph-ebinterface – zum Abgleich von Verhalten.
- **7.0:** https://github.com/austriapro/ebi7 und https://www.ebinterface.org/forum/ (Bereich „ebInterface 7.0“).
- AUSTRIAPRO veröffentlicht für 4.3–6.1 **kein** Schematron; die Prüfung läuft über das XSD plus eigene Regeln. Für
  7.0 ist Schematron geplant – es dient nur als Quelle und CI-Abgleich, nie als Laufzeitbestandteil (XSLT 2.0).

## Arbeitsweise

- Jede Regel bekommt Tests: mindestens ein positiver und ein negativer Fall.
- `TreatWarningsAsErrors` ist aktiv. XML-Doku-Kommentare für alle öffentlichen Typen (Deutsch).
- Öffentliche API klein halten; alles andere `internal`. Nach 1.0 gilt Semantic Versioning streng.
- Jede nutzerrelevante Änderung in `CHANGELOG.md` unter „Unveröffentlicht“ eintragen.
- README-Hinweis „nicht offiziell von AUSTRIAPRO“ nicht entfernen. Links im README absolut (github.com/…/blob/main/…), weil das README
  auch auf nuget.org angezeigt wird. Regeln für Beiträge stehen in CONTRIBUTING.md.
- Keine E-Mail-Adressen in Dateien (Testdaten nur mit reservierten Beispieldomains wie `example.org`); Commits nur mit
  der GitHub-Noreply-Adresse 14447036+haraldrohan@users.noreply.github.com; Sicherheitsmeldungen über GitHub Private
  Vulnerability Reporting.
- **Guardrails:** `.claude/hooks/git-guard.sh` sperrt für Claude Befehle, die Arbeit verwerfen, sowie Release-Tags
  und GitHub-Releases – das macht Harald selbst; nicht umgehen. Der Hook prüft den ganzen Befehlstext, auch
  Commit-Nachrichten: Nachrichten und Testfälle daher über Dateien übergeben. Der CI-Job `content` lehnt
  BRZ-Schemas/-Beispiele und fremde E-Mail-Adressen ab.
- Keine Wertungen über andere Firmen, Projekte oder Websites in öffentlichen Dateien – auch nicht in
  Commit-Nachrichten. Solche Notizen gehören in ~/.claude/ebinterface-hintergrund.md.

## Veröffentlichung auf NuGet

Über `.github/workflows/release.yml` mit Tag `v<Version>`, Freigabe im Environment `release` und Trusted Publishing.
Ablauf, Aufgabenteilung und Prüfung danach: Skill `nuget-release`.

## MCP-Server (`src/EbInterface.Net.Mcp`)

Zweites Paket im selben Repository (net10.0, weil das SDK ab 2.5 nur noch .NET 10 unterstützt; .NET-Tool `ebinterface-mcp`, SDK `ModelContextProtocol`), gleiche Version
wie die Bibliothek (`<Version>` in Directory.Build.props). Werkzeuge in `InvoiceTools.cs`: Dateipfade statt XML-Inhalt,
kompakte deutsche Textantworten, IBANs gekürzt. `explain_code` liest `docs/pruefregeln.md` (eingebettet) – neue
Codes dort eintragen, dann kennt sie auch der Server. Protokolltest startet den echten Server über stdio.

**Smart App Control** (auf Haralds Rechner aktiv) blockiert zeitweise frisch gebaute, unsignierte Test-DLLs
(„Anwendungssteuerungsrichtlinie hat diese Datei blockiert“). Kein Code-Fehler; die vollständige Testsuite läuft in der CI.

## Befehle

```
git submodule update --init   # einmalig nach dem Klonen
dotnet build
dotnet test
dotnet pack src/EbInterface.Net -c Release -o artifacts
```

## Stand und nächste Schritte

Erledigt für 4.3–6.1: Erkennung, XSD-Prüfung, e-Rechnung.gv.at (ERB-01 bis ERB-40), Modell und Reader, Writer 6.1
und Upgrade auf 6.1; MCP-Server; CI. **Aktuell veröffentlicht: 0.2.0 (2026-12-09)** – Verlauf im CHANGELOG.

Als Nächstes, in dieser Reihenfolge:
1. ebInterface 7.0, sobald ein Schemaentwurf vorliegt (Schema, Modellfelder, Reader, Writer mit `WriterOptions` und
   `WRT-02`, EN-16931-Regeln).
   Bis dahin austriapro/ebi7 beobachten.
2. Nach Bedarf der Hersteller: fehlende Modellteile (Extension, AdditionalInformation, Classification, Fremdwährung).
