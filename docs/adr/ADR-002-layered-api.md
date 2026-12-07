# ADR-002: API in layers

**Status:** Accepted

## Problem

The API has to be built in layers with EF Core and a relational database.

## Decision

- **Controllers** receive the request and send back the answer.
- **Services** check the business rules.
- **Repositories** read and save data with EF Core.
- Every layer has an interface and is added with dependency injection in `Program.cs`.
- The API sends and receives DTOs, not the database classes.
- The database is SQL Server.

## Result

- Every class has one job, so the code is easier to understand.
- There are more files, but every feature is built the same way.
- EF Core protects against SQL injection.
