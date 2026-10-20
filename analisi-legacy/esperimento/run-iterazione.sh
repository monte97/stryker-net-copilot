#!/bin/bash
# Esperimento 6: due round, un commit ciascuno.
set -u
cd "$(dirname "$0")/.."
export GH_TOKEN=$(gh auth token)
n=0
for R in A B; do
  n=$((n+1))
  P=$(awk -v r="## Round $R" '$0 ~ r {s=1} s && /^```$/ {f=!f; if(!f) exit; next} s && f' esperimento/06-protocollo.md)
  tag="06-$R"
  echo "=== $tag $(date '+%H:%M:%S')"
  copilot -p "$P" --allow-all-tools --deny-tool 'shell(git push)' --deny-tool 'shell(git commit)' \
    --share "esperimento/$tag-sessione.md" --log-dir esperimento/log > "esperimento/$tag-run.txt" 2>&1
  echo "exit $? ; $(grep -E 'AI Credits|Changes' esperimento/$tag-run.txt | tr '\n' ' ')"
  rm -rf tests/FlussiEnergia.Tests/TestResults
  git add tests esperimento
  git commit -q -m "Esperimento 6, round $R: test scritti da Copilot" || echo "nessuna modifica"
done
echo "=== fine $(date '+%H:%M:%S')"
