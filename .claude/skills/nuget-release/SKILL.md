---
name: nuget-release
description: Neue Version von EbInterface.Net und EbInterface.Net.Mcp auf nuget.org vorbereiten und nach der Veröffentlichung prüfen. Verwenden, wenn der Nutzer eine Version veröffentlichen, einen Release vorbereiten oder den Stand auf nuget.org prüfen will.
---

# Veröffentlichung auf nuget.org

Beide Pakete haben dieselbe Version (`<Version>` in `Directory.Build.props`) und gehen gemeinsam über
`.github/workflows/release.yml`. **Tag, Freigabe und GitHub-Release macht Harald selbst** – der Hook sperrt sie für
Claude, und ein Paket auf nuget.org lässt sich nicht löschen, nur verbergen.

## 1. Vorbereiten (Claude)

1. `<Version>` in `Directory.Build.props` setzen. Vor 1.0: inkompatible Änderungen → zweite Stelle erhöhen.
2. CHANGELOG: „Unveröffentlicht“ in `## [<Version>] – <Datum>` umbenennen, leeres „Unveröffentlicht“ darüber,
   Vergleichslinks am Ende ergänzen. Inkompatibles zuerst und deutlich, mit Umstellungstabelle.
3. README prüfen (Beispiele, Status-Tabelle; Links absolut, weil nuget.org das README zeigt).
4. Lokal: `dotnet build -c Release`, `dotnet test -c Release --no-build`, beide Pakete packen
   (`dotnet pack src/EbInterface.Net …` und `src/EbInterface.Net.Mcp`), `bash .github/scripts/check-content.sh`.
5. Committen, pushen, CI abwarten (Jobs `build` und `content`).

## 2. Veröffentlichen (Harald, im VS-Code-Terminal)

```
git tag v<Version>
git push origin v<Version>
```

Der Workflow prüft, dass Tag, `<Version>` und CHANGELOG-Abschnitt zusammenpassen, baut, testet, packt und wartet
dann im Job `publish` auf die Freigabe: Actions → Lauf → „Review deployments“ → `release` → „Approve and deploy“.
Der `!`-Modus von Claude Code funktioniert in der VS-Code-Erweiterung nicht.

Trusted Publishing (kein API-Schlüssel): Secret `NUGET_USER` = Profilname auf nuget.org; Regel auf nuget.org mit
Owner haraldrohan, Repository EbInterface.Net, Workflow release.yml, Environment release, für beide Pakete und nur
„Push only new package versions“. Ein neues Paket müsste dort erst erlaubt werden.

## 3. Prüfen (Claude)

- Lauf: `gh run list --workflow release.yml`; im Log „Your package was pushed“ für beide Pakete.
  `digest-mismatch: error` im Log ist eine Einstellung von download-artifact, kein Fehler.
- nuget.org: `https://api.nuget.org/v3-flatcontainer/<id kleingeschrieben>/index.json` zeigt die Version nach
  einigen Minuten; die Suche hinkt bis zu einer Stunde nach. Lokal vorher `dotnet nuget locals http-cache --clear`.
- GitHub-Release: legt release.yml **nicht** an. Text im Stil der bisherigen Releases als Datei vorbereiten
  (Kurzfassung, Hinweis „nicht von AUSTRIAPRO“, Pakettabelle mit Links auf die Version, Änderungen, Links auf
  CHANGELOG und Vergleich); Harald legt es an:
  `gh release create v<Version> --title "EbInterface.Net <Version>" --notes-file <Datei>`.
- Danach in CLAUDE.md unter „Stand“ die Version mit Datum eintragen.
