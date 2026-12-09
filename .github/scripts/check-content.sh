#!/usr/bin/env bash
# Prüft alle versionierten Dateien (ohne Submodule) auf Inhalte, die nicht ins
# Repository gehören. Läuft in der CI und lokal: bash .github/scripts/check-content.sh
set -u
cd "$(git rev-parse --show-toplevel)"
fail=0

# 1. Schemas und Beispiele von e-Rechnung.gv.at (alle Rechte vorbehalten, nur Referenz)
names=$(git ls-files | grep -iE -- '-bund\.xsd$|(^|/)example-ebi[0-9][^/]*\.xml$')
copyright=$(git grep -lI 'BRZ GmbH' -- '*.xml' '*.xsd')
if [ -n "$names$copyright" ]; then
  echo "::error::Schemas oder Beispiele von e-Rechnung.gv.at dürfen nicht ins Repository (siehe CLAUDE.md, Quellen):"
  printf '%s\n' $names $copyright | sort -u
  fail=1
fi

# 2. E-Mail-Adressen: nur reservierte Beispieldomains und die GitHub-Noreply-Adresse
# -o: je Adresse eine Zeile (Datei:Zeile:Adresse), damit eine erlaubte Adresse keine andere verdeckt
emails=$(git grep -noIE '[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}' \
  | grep -viE '@(example\.(org|com|net)|[a-z0-9.-]+\.example|users\.noreply\.github\.com)$')
if [ -n "$emails" ]; then
  echo "::error::E-Mail-Adressen gefunden. In Dateien sind nur Beispieldomains wie example.org erlaubt:"
  printf '%s\n' "$emails"
  fail=1
fi

[ $fail -eq 0 ] && echo "Inhaltsprüfung bestanden."
exit $fail
