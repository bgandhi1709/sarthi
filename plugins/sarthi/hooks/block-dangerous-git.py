#!/usr/bin/env python3
import json
import os
import re
import shlex
import subprocess
import sys

PROTECTED = {"main", "master"}

ALWAYS_HUMAN = [
    (r"\bgit\s+reset\s+--hard\b", "it discards work"),
    (r"\bgit\s+clean\s+-[a-zA-Z]*f", "it deletes untracked files"),
    (r"\bgit\s+branch\s+-D\b", "it deletes an unmerged branch"),
    (r"\bgit\s+checkout\s+\.(\s|$)", "it discards changes"),
    (r"\bgit\s+restore\s+\.(\s|$)", "it discards changes"),
    (r"\bgh\s+pr\s+merge\b", "merging is the human's decision"),
]

REWRITE_FLAGS = ("-f", "--force", "--mirror", "--all", "--delete", "-d", "--prune")


def block(command, reason):
    print(f"Blocked: '{command}': {reason}. Ask the human to run it with the ! prefix, or to approve another way.", file=sys.stderr)
    sys.exit(2)


def without_heredoc_bodies(command):
    lines, delimiter = [], None
    for line in command.splitlines():
        if delimiter:
            if line.strip() == delimiter:
                delimiter = None
            continue
        lines.append(line)
        found = re.search(r"<<-?\s*[\"']?([A-Za-z_][A-Za-z_0-9]*)[\"']?", line)
        delimiter = found.group(1) if found else None
    return "\n".join(lines)


def without_quoted_text(code):
    return re.sub(r"\"[^\"]*\"|'[^']*'", '""', code)


def git(directory, *args):
    result = subprocess.run(["git", "-C", directory, *args], capture_output=True, text=True)
    return result.stdout.strip() if result.returncode == 0 else None


def commit_count(directory, ref):
    count = git(directory, "rev-list", "--count", ref)
    return int(count) if count else 0


def git_args(segment):
    try:
        tokens = shlex.split(segment)
    except ValueError:
        tokens = segment.split()
    while tokens and re.match(r"^[A-Za-z_][A-Za-z_0-9]*=", tokens[0]):
        tokens = tokens[1:]
    if not tokens or tokens[0] != "git":
        return tokens, None
    rest = tokens[1:]
    while rest and rest[0].startswith("-"):
        rest = rest[2:] if rest[0] in ("-C", "-c") else rest[1:]
    return tokens, rest


def push_targets(args, branch):
    positional = [a for a in args[1:] if not a.startswith("-")]
    if len(positional) < 2:
        return [branch]
    targets = []
    for spec in positional[1:]:
        source, _, destination = spec.partition(":")
        name = (destination or source).removeprefix("refs/heads/")
        targets.append(branch if name == "HEAD" else name)
    return targets


def check_push(command, args, directory, branch):
    flags = [a for a in args[1:] if a.startswith("-")]
    if any(f in REWRITE_FLAGS or f.startswith("--force") for f in flags):
        block(command, "force, mirror and delete pushes rewrite shared history")
    if any(a.startswith(("+", ":")) for a in args[1:] if not a.startswith("-")):
        block(command, "a force or delete refspec rewrites shared history")
    for target in push_targets(args, branch):
        if target in PROTECTED and commit_count(directory, target) != 1:
            block(command, f"{target} changes only through a pull request the human merges")


def main():
    payload = json.load(sys.stdin)
    command = payload.get("tool_input", {}).get("command", "")
    directory = payload.get("cwd") or os.getcwd()
    code = without_heredoc_bodies(command)
    bare = without_quoted_text(code)

    for pattern, reason in ALWAYS_HUMAN:
        if re.search(pattern, bare):
            block(command, reason)

    branch = None
    for segment in re.split(r"&&|\|\||;|\n|\|", code):
        tokens, args = git_args(segment.strip())
        if tokens[:1] == ["cd"] and len(tokens) > 1:
            directory = os.path.join(directory, os.path.expanduser(tokens[1]))
            branch = None
            continue
        if not args:
            continue
        if branch is None:
            branch = git(directory, "symbolic-ref", "--short", "-q", "HEAD")
        verb, names = args[0], [a for a in args[1:] if not a.startswith("-")]
        if verb in ("checkout", "switch") and names:
            branch = names[0]
        elif verb == "branch" and "-m" in args and names:
            if len(names) == 1 or names[0] == branch:
                branch = names[-1]
        elif verb == "commit" and branch in PROTECTED and commit_count(directory, "HEAD") > 0:
            block(command, f"commits go on a story branch, never on {branch}")
        elif verb == "merge" and branch in PROTECTED:
            block(command, f"{branch} changes only through a pull request the human merges")
        elif verb == "push":
            check_push(command, args, directory, branch)


main()
