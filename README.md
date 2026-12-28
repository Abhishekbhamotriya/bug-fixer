# Production Bug Fixer Agent

When a .NET app crashes, this workflow reads the failing file, asks an LLM for a fix and a unit test, opens a Pull Request, checks the CI result and reports it on Telegram. A human reviews and merges.

![n8n workflow](screenshot.png)

## Flow

```
.NET app crashes
  -> exception middleware POSTs the error to an n8n webhook (header token)
  -> fetch the failing file from GitHub (path taken from the stack trace)
  -> Gemini returns root cause, fixed code and an xUnit test (structured output)
  -> create a branch named after error + file + line
       -> branch cannot be created: Telegram "No new PR created"
  -> commit the fix and the test
  -> open a Pull Request
  -> GitHub Actions runs the test
  -> wait 60s, read the result, send it to Telegram with the PR link
```

## Stack

ASP.NET Core minimal API, xUnit, n8n Cloud, Google Gemini, GitHub REST API, GitHub Actions, Telegram.

## Design decisions

- **Pull Request, not a direct push.** The workflow is built to write only to a new branch. Merging is a human step.
- **Tests decide, not the model.** The LLM's confidence score is shown only as information.
- **Authenticated webhook.** Requests need a secret header, so outsiders cannot send fake bug reports.
- **Limited GitHub token.** Fine-grained, this repository only (Contents and Pull requests).
- **Read-only CI.** AI-written test code runs with `contents: read`.
- **Prompt injection guard.** The prompt tells the model to treat error text and source code as data. This reduces the risk but does not remove it.
- **No duplicate PRs.** The same error at the same line maps to the same branch name.

## Setup

1. Fork or clone this repository.
2. Import `workflow.json` into n8n. Add credentials for GitHub, Gemini, Telegram and Header Auth (header name `X-Bug-Token`).
3. Replace `YOUR_CHAT_ID` and the repository owner and name in the nodes.
4. Publish the workflow.
5. In the `BuggyApp` folder:

```
dotnet user-secrets set "BugWebhookUrl" "<production webhook URL>"
dotnet user-secrets set "BugWebhookToken" "<same secret as Header Auth>"
dotnet run
```

## Demo

- `/customers/1/city` returns the city.
- `/customers/2/city` crashes (null address) and starts the workflow.
- Open the same URL again after the PR is created: no second PR.

## Limitations

- Tried on one small demo app with one kind of bug (null reference).
- Fixes a single file, found by a path pattern specific to `BuggyApp/`.
- CI shows the new test passes on the fixed code. It does not prove the test fails on the old code.
- "Never merges" comes from the workflow design. `main` has no branch protection.
- The duplicate check runs after the LLM call, so a repeated crash still costs one call.
- A shifted line number counts as a new bug. An old branch must be deleted before the same bug can be fixed again.
- The test file is always created new, so it fails if that test file already exists on `main`.
- The CI wait is fixed at 60 seconds.
- Stack traces and source code are sent to an external LLM.
- The rule "return Unknown for missing data" is specific to this demo.
