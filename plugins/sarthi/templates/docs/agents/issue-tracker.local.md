# Issue tracker: local files

Issues and specs for this repo live as Markdown files in the repo. No external service is needed.

## Conventions

- **An epic** is a folder: `.scratch/<epic-slug>/`, holding `spec.md` and an `issues/` folder.
- **An issue** is a file: `.scratch/<epic-slug>/issues/<NN>-<slug>.md`, numbered from `01` in dependency order (blockers first). Issues with no epic live in `.scratch/inbox/issues/`.
- **Front matter** on every issue:

  ```yaml
  ---
  status: todo        # todo, in-progress, done
  triage: needs-triage
  blocked-by: []      # issue numbers in the same epic
  ---
  ```

- **Create an issue**: write the file with the next free number.
- **Read an issue**: read the file.
- **List issues**: `grep -rl "status: todo" .scratch/*/issues/`, filtered by `triage:` as needed.
- **Comment on an issue**: append a dated `## <date>` section at the end of the file.
- **Apply or remove a label**: change the `triage:` line.
- **Close**: set `status: done` and append the closing note.

## When a skill says "publish to the issue tracker"

Write the file as above.

## When a skill says "fetch the relevant ticket"

Read the file.

## Wayfinding operations

The **map** is `.scratch/<epic-slug>/map.md` with the Notes, Decisions-so-far and Fog sections; **child tickets** are the epic's issue files; **blocking** is the `blocked-by` list; the **frontier** is the open issues whose blockers are all done, first by number; **claim** by setting `status: in-progress`.
