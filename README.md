# F5 — Several Agents in Parallel with Git Worktrees

CSC13114 · 23KTPM1 · Seminar research plan

This repository currently contains the study design and [team plan](plan.md). The demo, measurement script, and results are planned deliverables.

## Research question

How does scheduling two coding-agent tasks concurrently instead of sequentially affect time to a tested integration (seconds) and the number of conflicted files per run, when both schedules use separate Git worktrees?

A linked worktree gives each agent its own checkout and index while sharing the underlying repository. Start each agent on its own branch. Changes that overlap in the final merge can still produce a conflict. [Git worktree documentation](https://git-scm.com/docs/git-worktree) · [Git merge documentation](https://git-scm.com/docs/git-merge)

### Try the Git workflow

In a scratch repository with an initial commit and two unused sibling paths, run:

```sh
git worktree add -b demo-agent-a ../f5-agent-a HEAD
git worktree add -b demo-agent-b ../f5-agent-b HEAD
git worktree list
```

Open two separate coding-agent sessions and point each session at its assigned directory, `../f5-agent-a` or `../f5-agent-b`. Give each session its own task and start both before either finishes. Review and commit each change in its worktree, then integrate the branches from the original checkout. Practice once with edits to different files and once with different edits to the same line. If Git stops during a merge, list unmerged paths before resolving them. [Git worktree documentation](https://git-scm.com/docs/git-worktree) · [Git diff documentation](https://git-scm.com/docs/git-diff)

```sh
git merge --no-ff --no-edit demo-agent-a
git merge --no-ff --no-edit demo-agent-b
git diff --name-only --diff-filter=U
```

If a merge has conflicts, edit the affected files, stage the resolutions with `git add`, then run `git merge --continue`. Once both worktrees are clean, run `git worktree remove ../f5-agent-a` and `git worktree remove ../f5-agent-b`. [Git merge documentation](https://git-scm.com/docs/git-merge) · [Git worktree documentation](https://git-scm.com/docs/git-worktree)

## Experiment design

Use a small local Python HTTP API with two feature requests, such as `GET /health` and `GET /version`. Prepare two scenarios. In the first, the tasks touch separate modules. In the second, both edit the same route registry block. Run both schedules on each scenario so the comparison within a scenario varies only the schedule.

| Schedule | Task execution | Integration |
| --- | --- | --- |
| Baseline | Run A in worktree A, then B in worktree B. | After both finish, merge A then B and run the integration tests. |
| Treatment | Start A and B together in their own worktrees and wait for both. | After both finish, merge A then B and run the same integration tests. |

Start both branches from the same fixture commit within each scenario. For each paired run, use the same machine, Git/Python versions, agent inputs and recorded outputs, initial repository state, Git settings, merge order, resolution procedure, and tests. Task B starts from the fixture in both schedules. Disable Git `rerere` in benchmark copies so prior runs cannot automatically resolve later conflicts.

Capture five independent pairs of coding-agent sessions per scenario. Save each pair's prompts, raw outputs, task durations, and verified patches. For each pair, replay the same patches and recorded durations under both schedules in fresh benchmark copies. Alternate which schedule runs first across pairs. The replay executes real Git merges and tests locally without a model key. The timed replay estimates the scheduling effect from the recorded durations. Its timing cannot capture changes in agent latency, rate limits, or resource contention during live concurrent execution.

| Metric | Definition |
| --- | --- |
| Time to tested integration (s) | Elapsed time from the start of worktree setup through replay, merges, conflict resolution, and passing integration tests. |
| Merge conflicts (files/run) | Sum of distinct unmerged paths within each merge attempt, sampled immediately before resolution with `git diff --name-only --diff-filter=U`. Record merge exits and count attempts with conflicts as well. |
| Conflict resolution time (s) | Time from detection through completion of the expected merge resolution. Log test failures and unexpected merge errors with their stage and treat affected runs as failed. |

Report the median and min–max for each scenario and schedule, plus the median and min–max of paired differences (parallel minus sequential). Record all attempts, including failures, and state how many pairs contribute to each summary. Check that the integrated routes work after every merge sequence. With the same input patches and merge order, matching conflict counts across schedules are a reasonable hypothesis to test.

## Reproduce the measurement once implemented

Install Git and Python 3. The recorded benchmark environment will identify the tested versions. Replace `OWNER/REPO` with the public GitHub repository path.

```sh
git clone https://github.com/OWNER/REPO.git
cd REPO
python scripts/measure.py
```

The planned command will print summary statistics and write a new directory under `results/` for each invocation. Raw logs will include input identifiers, timings, merge exit codes, conflicted paths, and test output. The repository will include the fixture, verification tests, and replay records so a fresh clone can run the measurement without `knowledge/` or access to a model account.

## Official references

Consulted on 2026-12-07. Record the actual tool versions and cite official documentation or release notes for any release date, support status, or API claims used in the report.

- Creating, listing, and removing linked checkouts. [Git worktree documentation](https://git-scm.com/docs/git-worktree)
- Merge conflict detection and resolution. [Git merge documentation](https://git-scm.com/docs/git-merge)
- Selecting unmerged paths with `--diff-filter=U`. [Git diff documentation](https://git-scm.com/docs/git-diff)
