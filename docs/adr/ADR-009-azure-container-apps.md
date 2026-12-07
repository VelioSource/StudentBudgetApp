# ADR-009: Azure Container Apps

**Status:** Accepted

## Problem

The API has to run in Azure. Our Azure for Students account has some limits:
- not every region is allowed
- Azure cannot build the Docker image for us (ACR Tasks are blocked)
- the free database is not available in every region

## Decision

- The API runs in Azure Container Apps.
- We use a normal environment, not an "express" one, because express does not support managed identity (needed for Key Vault).
- The Docker image is stored in Azure Container Registry. It is built by GitHub Actions.
- The database is Azure SQL Basic.
- Everything is in the Spain Central region.

## Result

- Azure takes care of HTTPS and restarts.
- The database costs about 5 USD per month from the student credit.
