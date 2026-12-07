# ADR-007: Tests with xUnit

**Status:** Accepted

## Problem

We need unit tests and some API tests. The requirements do not say which test framework.

## Decision

- We use xUnit, because it is the standard for .NET and works in Visual Studio and in the pipeline.
- Unit tests test the rules in the Core project.
- Integration tests start the real API in memory with `WebApplicationFactory` and use an in-memory database.

## Result

- The tests are fast and do not need a real database or secrets.
- The in-memory database is not exactly the same as SQL Server, so we also test the app with Docker and Azure.
