# ADR-012: Logging

**Status:** Accepted

## Problem

We need structured logging, but the logs may not contain passwords, tokens or amounts.

## Decision

- We use the normal `ILogger` with templates, for example `Expense {ExpenseId} created for user {UserId}`.
- The logs are written as JSON.
- In Azure the logs go to Log Analytics.
- We only log ids.

## Result

- No extra library is needed.
- You can read the logs with `docker compose logs api` or `az containerapp logs show`.
