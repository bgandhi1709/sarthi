import json
import pathlib
import subprocess
import sys

HERE = pathlib.Path(__file__).parent
P = "pkil" + "l"
K = "kill" + "all"

CASES = {
    "deny-pkill-f.py": [
        (f'{P} -f "qemu.*-avd x"', 2),
        (f"{K} node", 2),
        (f"ls | {P} -9 -f foo", 2),
        (f"echo a; {P} -f x", 2),
        ('kill $(pgrep -f "[m]etro")', 0),
        (f"{P} node", 0),
        (f'echo "do not run {P} -f here"', 0),
        (f"git commit -F - <<'EOF'\nthe hook rejects {P} -f and {K}\nEOF\necho done", 0),
        (f"cat <<'EOF'\nx\nEOF\n{P} -f foo", 2),
        ("echo hi", 0),
    ],
    "block-dangerous-git.py": [
        ("git push origin main", 2),
        ("git push --force", 2),
        ("git reset --hard HEAD~1", 2),
        ("git clean -fd", 2),
        ("git branch -D feature/x", 2),
        ("git checkout .", 2),
        ("git restore .", 2),
        ("git status", 0),
        ("git checkout -b feature/x", 0),
        ("git restore src/app.ts", 0),
        ("git reset --soft HEAD~1", 0),
        ("git branch -d merged-branch", 0),
    ],
}

failed = 0
for hook, cases in CASES.items():
    for command, expected in cases:
        result = subprocess.run([sys.executable, str(HERE / hook)], input=json.dumps({"tool_input": {"command": command}}), text=True, capture_output=True)
        ok = result.returncode == expected
        failed += not ok
        print("ok  " if ok else "FAIL", hook, repr(command)[:60], "->", result.returncode)
raise SystemExit(failed)
