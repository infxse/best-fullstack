# AI tickets

Add the label `ai-ticket` to an issue and an agent implements it on the branch `ai/issue-<number>`. A second agent reviews
the branch. Once it approves, the pull request is opened, and you merge.
This is stage 2 of #24. Issues without the label, and `learning` issues, are never touched.

## Setup (once)

1. Create a GitHub App for the author (Settings, Developer settings, GitHub Apps). Webhook off.
   Repository permissions: **Contents**, **Pull requests**: read and write. **Issues**: read. Nothing else,
   and no **Workflows** permission. Install it on this repository only.
2. In the repository under Settings, Secrets and variables, Actions:
   - Variable `AI_AUTHOR_CLIENT_ID`: the app's client ID
   - Secret `AI_AUTHOR_PRIVATE_KEY`: a private key of the app
   - Secret `CLAUDE_CODE_OAUTH_TOKEN` (from `claude setup-token`) **or** `ANTHROPIC_API_KEY`
   - Variable `AI_ENABLED`: `true`
3. Set a spending limit at Anthropic (API key only).

## Use

- Only the repository owner can start a run, and only on issues the owner wrote.
- The agent gets the title and text as they were when you added the label. Comments are ignored.
- Editing the issue or removing the label before the run ends means no branch is pushed.
- The pull request has one commit per logical change. If a message does not follow our commit format, or the agent
  leaves changes uncommitted, the run fails and no branch is pushed.
- Label one ticket at a time: GitHub keeps only one run waiting.

## Review

When CI is done on an `ai/issue-*` branch, `ai-reviewer.yml` starts:

- CI failed, or the reviewer asks for changes: an agent pushes fixes, and CI and the review start again. At most 3 times.
- The reviewer approves: the pull request is opened, with a comment **ready for you to merge**. It never merges.
- After 3 fixes, or when the review did not finish: the run fails, and a comment **needs you** on the issue mentions
  the assignees, or the owner if there are none.
- To try again, open the run linked in that comment and choose **Re-run all jobs**. That allows 3 new fixes.
- Every later push to the branch is reviewed too, but GitHub does not block a merge before that review is done.

## Stop

Set `AI_ENABLED` to `false`, and cancel a running job under Actions.
Removing `ai-ticket` from the issue stops the review of its branch.

## Limits to know

- The agent runs code (builds and tests) while it holds the Claude token. Read an issue before you label it.
- The reviewer names changes to protected areas (login, dependencies, migrations), but nothing enforces that.
  Check them yourself. It is also only an AI: its approval does not replace your review.
