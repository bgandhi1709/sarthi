#!/usr/bin/env python3
import json
import re
import sys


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


command = json.load(sys.stdin).get("tool_input", {}).get("command", "")
code = without_quoted_text(without_heredoc_bodies(command))

if re.search(r"(^|[;&|(`\s])(pkill\b[^|;&\n]*\s-[A-Za-z]*f|killall)(\s|$)", code):
    print("Stop a process by PID: kill $(pgrep -f '[n]ame'). The brackets keep the pattern out of your own command line, so the shell running it survives.", file=sys.stderr)
    sys.exit(2)
