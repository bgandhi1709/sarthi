# Issue tracker: GitHub

Issues and specs for this repo live as GitHub issues in `{{OWNER}}/{{REPO}}`. Use the `gh` CLI for all operations.

## Board

- **Project:** `{{BOARD_TITLE}}`, number `{{BOARD_NUMBER}}`, owner `{{BOARD_OWNER}}`.
- **Status field:** `Todo`, `In Progress`, `Done`.
- **Epics are milestones.** There is no epic issue type: a spec issue and its stories share one milestone.
- **Add an issue to the board:** `gh project item-add {{BOARD_NUMBER}} --owner {{BOARD_OWNER}} --url <issue-url>`.
- **No labels.** The milestone says which release a story belongs to, the Status where it is, and each story opens with the business value it delivers.
- **The next story** is the top `Todo` item in the current milestone with no open blocker. Every new session starts there: the board is the memory.

## When a skill names a triage role

This repo uses no labels. Map the role to the board instead:

| Role | Here |
|---|---|
| ready for the agent | Status `Todo`, no open blocker |
| needs the human | the body opens with a **For you:** list of the steps only the human can do |
| needs information | a comment on the issue with the open question |
| won't do | the issue closed with the reason |

## Conventions

- **Create an issue**: `gh issue create --title "..." --body "..."`. Use a heredoc for multi-line bodies.
- **Read an issue**: `gh issue view <number> --comments`.
- **List issues**: `gh issue list --state open --milestone "<milestone>" --json number,title,body`.
- **Comment on an issue**: `gh issue comment <number> --body "..."`
- **Blocking**: GitHub's native issue dependencies: `gh api --method POST repos/{{OWNER}}/{{REPO}}/issues/<child>/dependencies/blocked_by -F issue_id=<blocker database id>` (the id from `gh api repos/{{OWNER}}/{{REPO}}/issues/<n> --jq .id`). Where they are not available, a `Blocked by: #<n>` line at the top of the body.
- **Close**: `gh issue close <number> --comment "..."`

Infer the repo from `git remote -v`; `gh` does this automatically when run inside a clone.

GitHub shares one number space across issues and PRs, so a bare `#42` may be either: resolve with `gh pr view 42` and fall back to `gh issue view 42`.

## When a skill says "publish to the issue tracker"

Create a GitHub issue.

## When a skill says "fetch the relevant ticket"

Run `gh issue view <number> --comments`.
