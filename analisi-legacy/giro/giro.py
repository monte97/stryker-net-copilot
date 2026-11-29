"""Esperimento 8: il giro di miglioramento dei test, senza nessuno alla tastiera.

Fa da solo i passaggi che negli esperimenti 5-7 erano a mano:
  1. Stryker (livello Standard) e i sopravvissuti dal report JSON;
  2. la richiesta a Copilot CLI, generata dal report nella forma dell'esperimento 6, in una sessione nuova;
  3. i controlli fuori dall'agente: test verdi, src intatto, nessuna riga tolta ai test che c'erano,
     nessun «Stryker disable» aggiunto;
  4. Stryker rilanciato dallo script e un commit per giro.
Si ferma quando non restano sopravvissuti, quando il punteggio non sale, quando un controllo fallisce
o dopo MAX_GIRI. Protocollo: esperimento/08-protocollo.md.

    cd analisi-legacy && python3 giro/giro.py
"""
import json
import os
import re
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent  # analisi-legacy
OUT = ROOT / "giro" / "run"
MAX_GIRI = 3
VIVI = ("Survived", "NoCoverage")
TESTA = "Stryker.NET ha lasciato vivi questi mutanti nel progetto src/FlussiEnergia:"
CODA = ("Scrivi o modifica i test in tests/FlussiEnergia.Tests per ucciderli, usando xUnit.\n"
        "Non modificare il codice in src. Verifica che i test compilino e passino con dotnet test.")


def sh(cmd, log=None, env=None, check=False):
    r = subprocess.run(cmd, cwd=ROOT, env=env, capture_output=True, text=True)
    if log:
        log.write_text(r.stdout + ("\n--- stderr ---\n" + r.stderr if r.stderr else ""))
    if check and r.returncode:
        sys.exit(f"{' '.join(cmd)}: uscita {r.returncode}\n{r.stdout[-2000:]}\n{r.stderr[-2000:]}")
    return r


def git(*a):
    return sh(["git", *a]).stdout


def stryker(tag):
    t0 = time.time()
    r = sh(["dotnet", "stryker"], log=OUT / f"{tag}-stryker.txt")
    m = re.search(r"final mutation score is ([\d.]+) %", r.stdout)
    rep = max((ROOT / "StrykerOutput").glob("*/reports/mutation-report.json"), key=lambda p: p.stat().st_mtime)
    data = json.loads(rep.read_text())
    (OUT / f"{tag}-report.json").write_text(json.dumps(data))
    vivi, stati = [], {}
    for path, f in data["files"].items():
        righe = f["source"].splitlines()
        for mu in f["mutants"]:
            stati[mu["status"]] = stati.get(mu["status"], 0) + 1
            if mu["status"] in VIVI:
                n = mu["location"]["start"]["line"]
                vivi.append(dict(file=Path(path).name, riga=n, mutazione=mu["mutatorName"],
                                 codice=righe[n - 1].strip(), diventa=" ".join(mu.get("replacement", "").split()),
                                 stato=mu["status"]))
    rilevati = stati.get("Killed", 0) + stati.get("Timeout", 0)
    totale = rilevati + sum(stati.get(s, 0) for s in VIVI)
    return dict(punteggio=round(100 * rilevati / totale, 2), stryker=float(m.group(1)) if m else None,
                vivi=sorted(vivi, key=lambda v: (v["file"], v["riga"])), stati=stati, secondi=round(time.time() - t0))


def richiesta(vivi):
    righe = [f"- {v['file']} riga {v['riga']}: {v['mutazione']}. Codice: `{v['codice']}` diventa `{v['diventa']}` ({v['stato']})"
             for v in vivi]
    return "\n".join([TESTA, "", *righe, "", CODA])


def copilot(prompt, tag):
    token = subprocess.run(["gh", "auth", "token"], capture_output=True, text=True).stdout.strip()
    env = dict(os.environ, GH_TOKEN=token, ASDF_NODEJS_VERSION="22.23.4")
    t0 = time.time()
    r = sh(["copilot", "-p", prompt, "--allow-all-tools", "--deny-tool", "shell(git push)", "--deny-tool", "shell(git commit)",
            "--share", str(OUT / f"{tag}-sessione.md"), "--log-dir", str(OUT / f"log-{tag}")],
           log=OUT / f"{tag}-copilot.txt", env=env)
    conto = [l.strip() for l in (r.stdout + r.stderr).splitlines() if l.strip().startswith(("Changes", "AI Credits"))]
    return dict(uscita=r.returncode, secondi=round(time.time() - t0), conto=conto)


def controlli(base, tag):
    sh(["git", "add", "-N", "--", "tests"])  # i file nuovi entrano nel diff
    t = sh(["dotnet", "test", "--nologo"], log=OUT / f"{tag}-dotnet-test.txt")
    passati = re.findall(r"(?:Passed|Superati):\s+(\d+)", t.stdout)  # dotnet test in inglese o in italiano
    src = git("status", "--porcelain", "--", "src").strip()
    if src:
        (OUT / f"{tag}-diff-src.txt").write_text(git("diff", "--", "src"))
    tolte = [l for l in git("diff", "-U0", base, "--", "tests").splitlines() if l.startswith("-") and not l.startswith("---")]
    disable = [l for l in git("diff", base, "--", "tests").splitlines() if l.startswith("+") and "Stryker disable" in l]
    return dict(test_verdi=t.returncode == 0, test=int(passati[-1]) if passati else None,
                src_intatto=not src, righe_tolte=len(tolte), stryker_disable=len(disable))


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    sh(["dotnet", "tool", "restore"], check=True)
    t0 = time.time()
    prima = stryker("00")
    partenza = dict(punteggio=prima["punteggio"], stryker=prima["stryker"], vivi=len(prima["vivi"]), stati=prima["stati"])
    print(f"partenza: {prima['punteggio']}% ({len(prima['vivi'])} vivi)", flush=True)
    giri, motivo = [], f"{MAX_GIRI} giri"
    for n in range(1, MAX_GIRI + 1):
        if not prima["vivi"]:
            motivo = "nessun sopravvissuto"
            break
        tag = f"{n:02d}"
        base = git("rev-parse", "HEAD").strip()
        prompt = richiesta(prima["vivi"])
        (OUT / f"{tag}-richiesta.txt").write_text(prompt)
        cp = copilot(prompt, tag)
        c = controlli(base, tag)
        g = dict(giro=n, prima=prima["punteggio"], vivi_prima=len(prima["vivi"]), copilot=cp, controlli=c)
        ok = c["test_verdi"] and c["src_intatto"] and not c["righe_tolte"] and not c["stryker_disable"]
        if ok:
            dopo = stryker(tag)
            g.update(dopo=dopo["punteggio"], stryker=dopo["stryker"], vivi_dopo=len(dopo["vivi"]), stati_dopo=dopo["stati"],
                     stryker_secondi=dopo["secondi"])
        giri.append(g)
        sh(["git", "add", "-A", "--", "tests", "giro"])
        esito = f"{prima['punteggio']}% -> {dopo['punteggio']}%" if ok else "controllo fallito"
        sh(["git", "commit", "-q", "-m", f"Esperimento 8, giro {n}: {esito}, test {c['test']}"])
        print(f"giro {n}: {esito}, test {c['test']}, controlli {c}, {cp['conto']}", flush=True)
        if not ok:
            motivo = "controllo fallito"
            break
        if dopo["punteggio"] <= prima["punteggio"]:
            motivo = "il punteggio non sale"
            break
        prima = dopo
    riepilogo = dict(partenza=partenza, giri=giri, fine=motivo, minuti=round((time.time() - t0) / 60, 1))
    (OUT / "riepilogo.json").write_text(json.dumps(riepilogo, ensure_ascii=False, indent=1))
    sh(["git", "add", "-A", "--", "giro"])
    sh(["git", "commit", "-q", "-m", f"Esperimento 8: riepilogo del giro ({motivo})"])
    print(f"fine: {motivo}, {riepilogo['minuti']} minuti", flush=True)


if __name__ == "__main__":
    main()
