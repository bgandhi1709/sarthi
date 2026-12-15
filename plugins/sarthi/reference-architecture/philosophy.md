# Philosophy

The rules in this architecture all come from a handful of beliefs. When a new situation is not covered by a rule, decide it from these.

## 1. The human decides; the agent does the legwork

The agent plans, builds, verifies and reviews at speed. The human approves the plan, the commit, the push and the merge. Every gate where a mistake becomes expensive belongs to a person. Hooks enforce the ones that matter most.

## 2. Consistency beats preference

Every kind of class has a suffix, and the suffix fixes its folder, base class, dependencies and registration. Before writing a class, open the nearest one of the same kind and copy its shape. A codebase where every endpoint looks the same is one an agent extends correctly on the first try and a human reviews in minutes.

## 3. Decisions live in the repo, not in heads or chats

Domain words go in `GLOSSARY.md`. Hard-to-reverse calls go in an ADR. Smaller calls go in a numbered, dated decision log that is appended, never rewritten. A fresh session reads the same record a new teammate would. When a request departs from the record, the agent stops and asks first (the divergence guard).

## 4. Mechanical rules become checks; judgement stays in the standards

A rule a linter, an analyzer, a test or a hook can enforce is enforced there, never trusted to a sentence. Layer references, suffixes, one type per file, banned imports, comment-free code, options without defaults: all are tests or lint rules. `CODING_STANDARDS.md` keeps only what needs judgement, and the reviewer reads it, not the implementer.

## 5. Write less code

Reuse is the default; creating is the exception. A generic service and repository serve a plain resource with no code of their own. A small, safe, well-known package beats hand-written boilerplate, after its licence and known vulnerabilities are checked. Dead code is deleted in the change that made it dead.

## 6. No comments

A comment means the code is too complicated: rename, extract or simplify until a senior engineer reads it without one. The reason for a decision goes in the ADR or the decision log, where it can be found and superseded. A pre-commit script fails a commit that adds a comment.

## 7. Fail loudly, early and in one way

A missing setting stops the app at start-up, not on the first request that needs it. A failure the caller must see is one exception type carrying a code, mapped to a problem response in one place. A service never returns `null`, `false` or a status code to mean "it went wrong".

## 8. Every write is safe to repeat

Networks retry, users double-tap, brokers redeliver. Adds carry a client id, events are recorded before they are sent, deletes ignore what is already gone, and concurrency is the database's job (transactions, row locks, unique keys), never an in-memory flag.

## 9. Store the least, and where it fits

Each kind of data lives in the store built for it. Personal data is stored only when the product needs it, never on the device when the server can serve it, and never in a log, a URL or an error. Where possible the server stores personal fields it cannot read.

## 10. The slowest real device is the reference

Performance rules are hard rules, checked in every review against a named reference environment: the cheapest phone and the slowest network the product must serve. What is slow or leaks there is a defect, whatever a fast laptop shows. The user can always leave a screen.

## 11. Run it for real before calling it done

Tests prove the code does what the tests say. Verification proves it does what the user needs: on a real device or a real deployed environment, with every scenario written down and each acceptance criterion mapped to the run that proves it. Tests written before the run are reviewed against what the run showed.

## 12. Every miss becomes a check

After each piece of work, a retro asks what went wrong and why it was not caught. A mechanical miss becomes a hook, a lint rule or a test; a judgement miss becomes a line in the standards. The same mistake is never caught by hand twice.
