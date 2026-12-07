# ADR-008: Docker Compose

**Status:** Accepted

## Problem

The API and the database have to run in containers. Other people should be able to run the backend without installing SQL Server.

## Decision

- The API has a Dockerfile.
- `docker-compose.yml` starts two containers: the API and SQL Server.
- The passwords are in a `.env` file that is not in Git.
- In Azure the API runs as the same Docker image, but the database is Azure SQL.

## Result

- One command starts the whole backend.
- In Azure, Azure SQL takes care of backups and updates for us.
