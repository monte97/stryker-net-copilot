#!/bin/bash
# Lancia Copilot su ogni componente, un lotto alla volta, e salva ogni lotto in un commit.
set -u
cd "$(dirname "$0")/.."
TEMPLATE=$(awk '/^```$/{f=!f;next} f' esperimento/04-protocollo.md)
export GH_TOKEN=$(gh auth token)
n=0
for C in MessageValidator UnitNormalizer Deduplicator WindowAssigner DeviceWindowAggregator AnomalyDetector SiteReportBuilder TelemetryPipeline; do
  n=$((n+1)); tag=$(printf "04-%02d-%s" $n $C)
  P=${TEMPLATE//\{CLASSE\}/$C}
  echo "=== $tag $(date '+%H:%M:%S')"
  copilot -p "$P" --allow-all-tools --deny-tool 'shell(git push)' --deny-tool 'shell(git commit)' \
    --share "esperimento/$tag-sessione.md" --log-dir esperimento/log > "esperimento/$tag-run.txt" 2>&1
  echo "exit $? ; $(grep -E 'AI Credits|Changes' esperimento/$tag-run.txt | tr '\n' ' ')"
  rm -rf tests/TelemetryAnalytics.Tests/TestResults
  git add tests esperimento
  git commit -q -m "Esperimento 4, lotto $n: test di $C scritti da Copilot" || echo "nessuna modifica"
done
echo "=== fine $(date '+%H:%M:%S')"
