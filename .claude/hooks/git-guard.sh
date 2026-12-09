#!/usr/bin/env bash
# PreToolUse-Hook für Claude Code: sperrt Git-Befehle, die Arbeit unwiderruflich
# verwerfen oder eine Veröffentlichung auslösen. Exit-Code 2 = Befehl wird nicht
# ausgeführt, stderr geht als Begründung an Claude.
# Bewusst ohne jq: Geprüft wird die gesamte JSON-Eingabe des Werkzeugaufrufs.

input=$(cat)

block() {
  echo "Gesperrt durch .claude/hooks/git-guard.sh: $1" >&2
  echo "Wenn das wirklich gewollt ist, den Befehl selbst im Terminal ausführen." >&2
  exit 2
}

has() { printf '%s' "$input" | grep -qE -- "$1"; }

# Arbeit verwerfen
has 'git[^|;&]* push[^|;&]*(--force|[[:space:]]-f([[:space:]]|\\|"|$))' && block "Force-Push"
has 'git[^|;&]* reset[^|;&]*--hard'                                  && block "git reset --hard"
has 'git[^|;&]* clean[^|;&]*[[:space:]]-[a-zA-Z]*f'                    && block "git clean -f"
has 'git[^|;&]* branch[^|;&]*[[:space:]](-D|--delete[[:space:]]+--force)' && block "git branch -D"
has 'git[^|;&]* (checkout|restore)[^|;&]*[[:space:]](--[[:space:]]+)?\.([[:space:]]|\\|"|$)' && block "git checkout/restore . (verwirft alle Änderungen)"

# Veröffentlichung: Ein Tag v* startet release.yml und damit nuget.org
has 'git[^|;&]* tag[^|;&]*[[:space:]]v[0-9]'                            && block "Release-Tag anlegen (startet die Veröffentlichung)"
has 'git[^|;&]* push[^|;&]*([[:space:]]v[0-9]|--tags|refs/tags)'        && block "Tag pushen (startet die Veröffentlichung)"
has 'gh[^|;&]* release[[:space:]]+create'                              && block "GitHub-Release anlegen"

exit 0
