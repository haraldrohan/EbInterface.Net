---
name: test-upload
description: Synthetische ebInterface-Testrechnungen in den Test-Upload von e-Rechnung.gv.at laden, um Regeln der Bibliothek gegen das Portal abzugleichen. Verwenden, wenn eine ERB-Regel neu entsteht oder sich ändert, wenn Portal und Bibliothek unterschiedlich urteilen, oder wenn der Nutzer den Test-Upload erwähnt.
---

# Abgleich mit dem Test-Upload von e-Rechnung.gv.at

Der Test-Upload ist die endgültige Instanz dafür, was e-Rechnung.gv.at annimmt:
https://test.erechnung.gv.at/go/test_upload – ohne Anmeldung, ohne USP.

## Regeln

- **Nur eigene, synthetische Testrechnungen** hochladen, nie echte Rechnungsdaten.
- **Höchstens etwa eine Anfrage pro 45 Sekunden**, sonst sperrt das Portal vorübergehend.
- Testdaten brauchen **gültige UID-Nummern** (Prüfziffer) und **Datumswerte in der Zukunft** (Zahlungsziel, Skonto).
- E-Mail-Adressen nur mit Beispieldomains wie `example.org`.

## Ablauf

1. Testrechnung nach dem Vorbild von `tests/EbInterface.Net.Tests/TestData/<ver>/` erstellen, je Fall eine Datei.
2. Vorher lokal prüfen (`EbInterfaceValidator` mit `ValidationProfile.ERechnungGvAt`), damit nur der zu klärende
   Punkt offen ist.
3. Hochladen: Seite laden (Sitzungs-Cookie behalten), `$ph_nonce` aus dem Formular lesen, dann POST mit
   `invoice` (Datei), `action=perform` und `$ph_nonce`. Fremde Werte mit `curl --form-string` senden, nicht `-F`.
4. Antwort auswerten: Fehlercodes des Portals (z. B. `AF-0069`, `EBI61-0121`) und Text festhalten.

## Ergebnisse festhalten

- In `docs/pruefregeln.md`, Abschnitt „Abgleich mit dem Test-Upload“: Datum, was bestätigt ist, was das Portal
  zusätzlich prüft (mit Portal-Code), was offline nicht prüfbar ist.
- Neue Regel → neuer ERB-Code in `docs/pruefregeln.md` mit Vermerk „Vom Test-Upload gemeldet (Code)“, Tests positiv
  und negativ, CHANGELOG.
- Wo das Portal großzügiger ist als die Regelseite: Warnung statt Fehler und die Auslegung dokumentieren
  (Falsch-Positive vermeiden).

## Bekannte Grenzen

- Existenz von Einkäufergruppen (AF-0094) und die interne Referenz anderer Empfänger (AF-0126) prüft nur das Portal.
- Bestellnummern des Bundes werden im Testsystem nicht auf Existenz geprüft.
- Bund-Beispiele (`https://www.erechnung.gv.at/files/xml/example-ebi61.xml`, ebenso ebi60, ebi50, ebi43,
  ebi43-finalsettlement) nur lokal als Referenz verwenden, nie committen. Sie bestehen das Profil ohne Fehler; nur
  ebi43-finalsettlement erzeugt ERB-09 (FS/FN/FBG fehlen, Stand 2026-09-25) – nach Regeländerungen erneut prüfen.
