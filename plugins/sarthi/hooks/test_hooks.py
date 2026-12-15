import json
import pathlib
import subprocess
import sys
import tempfile

HERE = pathlib.Path(__file__).parent
P = "pkil" + "l"
K = "kill" + "all"


def make_repo(root, name, commits, branch):
    path = root / name
    path.mkdir()
    run = lambda *a: subprocess.run(["git", "-C", str(path), *a], check=True, capture_output=True)
    run("init", "-q", "-b", "main")
    run("config", "user.name", "t")
    run("config", "user.email", "t@example.com")
    for i in range(commits):
        run("commit", "-q", "--allow-empty", "-m", f"c{i}")
    if branch != "main":
        run("checkout", "-q", "-b", branch)
    return str(path)


root = pathlib.Path(tempfile.mkdtemp())
FRESH = make_repo(root, "fresh", 0, "main")
BOOT = make_repo(root, "boot", 1, "main")
ON_MAIN = make_repo(root, "onmain", 2, "main")
ON_STORY = make_repo(root, "onstory", 2, "feature/7-sale")

CASES = {
    "deny-pkill-f.py": [
        (f'{P} -f "qemu.*-avd x"', 2, None),
        (f"{K} node", 2, None),
        (f"ls | {P} -9 -f foo", 2, None),
        (f"echo a; {P} -f x", 2, None),
        ('kill $(pgrep -f "[m]etro")', 0, None),
        (f"{P} node", 0, None),
        (f'echo "do not run {P} -f here"', 0, None),
        (f"git commit -F - <<'EOF'\nthe hook rejects {P} -f and {K}\nEOF\necho done", 0, None),
        (f"cat <<'EOF'\nx\nEOF\n{P} -f foo", 2, None),
        ("echo hi", 0, None),
    ],
    "block-dangerous-git.py": [
        ("git reset --hard HEAD~1", 2, ON_STORY),
        ("git clean -fd", 2, ON_STORY),
        ("git branch -D feature/x", 2, ON_STORY),
        ("git checkout .", 2, ON_STORY),
        ("git restore .", 2, ON_STORY),
        ("gh pr merge 12 --squash", 2, ON_STORY),
        ("git status", 0, ON_STORY),
        ("git restore src/app.ts", 0, ON_STORY),
        ("git reset --soft HEAD~1", 0, ON_STORY),
        ("git branch -d merged-branch", 0, ON_STORY),
        ("git push -u origin feature/7-sale", 0, ON_STORY),
        ("git push -u origin HEAD", 0, ON_STORY),
        ("git push", 0, ON_STORY),
        ("git commit -m 'Record a sale'", 0, ON_STORY),
        ("git merge main", 0, ON_STORY),
        ("git push origin main", 2, ON_STORY),
        ("git push origin feature/7-sale:main", 2, ON_STORY),
        ("git push origin HEAD:refs/heads/main", 2, ON_STORY),
        ("git push --force", 2, ON_STORY),
        ("git push --force-with-lease origin feature/7-sale", 2, ON_STORY),
        ("git push origin +feature/7-sale", 2, ON_STORY),
        ("git push origin :feature/old", 2, ON_STORY),
        ("git push --delete origin feature/old", 2, ON_STORY),
        ("git push --mirror", 2, ON_STORY),
        ("git commit -m x", 2, ON_MAIN),
        ("git add -A && git commit -m x", 2, ON_MAIN),
        ("git push", 2, ON_MAIN),
        ("git push -u origin HEAD", 2, ON_MAIN),
        ("git merge feature/7-sale", 2, ON_MAIN),
        ("git checkout -b feature/8-stock && git commit -m x", 0, ON_MAIN),
        ("git switch -c feature/8-stock; git commit -m x && git push -u origin feature/8-stock", 0, ON_MAIN),
        ("git branch -m main docs/plan && git commit -m x", 0, ON_MAIN),
        ("git pull", 0, ON_MAIN),
        (f"cd {ON_MAIN} && git commit -m x", 2, ON_STORY),
        (f"cd {ON_STORY} && git push origin feature/7-sale", 0, ON_MAIN),
        ("git commit --allow-empty -m 'Initial commit'", 0, FRESH),
        ("git push -u origin main", 0, BOOT),
        ("git commit -F - <<'EOF'\nNever git push origin main or gh pr merge\nEOF", 0, ON_STORY),
        ('echo "git push origin main"', 0, ON_STORY),
    ],
}

failed = 0
for hook, cases in CASES.items():
    for command, expected, cwd in cases:
        payload = {"tool_input": {"command": command}, **({"cwd": cwd} if cwd else {})}
        result = subprocess.run([sys.executable, str(HERE / hook)], input=json.dumps(payload), text=True, capture_output=True)
        ok = result.returncode == expected
        failed += not ok
        where = pathlib.Path(cwd).name if cwd else "-"
        print("ok  " if ok else "FAIL", hook, f"[{where}]", repr(command)[:70], "->", result.returncode)
raise SystemExit(failed)
