#!/usr/bin/env python3
import json
import re
import sys

DANGEROUS = [
    r"\bgit\s+push\b",
    r"\bgit\s+reset\s+--hard\b",
    r"\bgit\s+clean\s+-[a-zA-Z]*f",
    r"\bgit\s+branch\s+-D\b",
    r"\bgit\s+checkout\s+\.(\s|$)",
    r"\bgit\s+restore\s+\.(\s|$)",
]

command = json.load(sys.stdin).get("tool_input", {}).get("command", "")

for pattern in DANGEROUS:
    if re.search(pattern, command):
        print(f"Blocked: '{command}' needs the human. Ask them to run it with the ! prefix, or to approve another way.", file=sys.stderr)
        sys.exit(2)
