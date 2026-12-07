# ADR-013: Migrations at start-up

**Status:** Accepted

## Problem

The database in Docker and in Azure starts empty, and it is not easy to run `Update-Database` there.

## Decision

The API runs the migrations itself when it starts (`db.Database.Migrate()` in `Program.cs`). This is skipped in the tests.

## Result

- A new database works without doing anything by hand.
- If the API cannot reach the database, it does not start. You can see why in the logs.
