#!/bin/bash
# Esperimento 7: una sessione, il prompt del protocollo, poi un commit.
set -u
cd "$(dirname "$0")/.."
export GH_TOKEN=$(gh auth token)
export ASDF_NODEJS_VERSION=22.23.4
P=$(awk '/^## Prompt/ {s=1} s && /^```$/ {f=!f; if(!f) exit; next} s && f' esperimento/07-protocollo.md)
echo "=== 07 $(date '+%H:%M:%S')"
copilot -p "$P" --allow-all-tools --deny-tool 'shell(git push)' --deny-tool 'shell(git commit)' \
  --share "esperimento/07-sessione.md" --log-dir esperimento/log7 > "esperimento/07-run.txt" 2>&1
echo "exit $? ; $(grep -E 'AI Credits|Changes' esperimento/07-run.txt | tr '\n' ' ')"
rm -rf tests/FlussiEnergia.Tests/TestResults
echo "=== fine $(date '+%H:%M:%S')"
