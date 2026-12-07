# ADR-011: GitHub Actions

**Status:** Accepted (this is a change from the Design)

## Problem

The Design says GitLab CI/CD, but our code is on GitHub. The pipeline has to test every push and deploy on merge to `main`.

## Decision

We use GitHub Actions (`.github/workflows/ci-cd.yml`) with two jobs:
1. **build-and-test** - runs on every push
2. **deploy** - only on `main` and only when the tests pass. It builds the Docker image, pushes it to Azure and updates the API.

The MAUI app is not built in the pipeline, because it cannot be built on Linux.

## Result

- The code and the pipeline are in the same place.
- Every image has the commit id as name, so you can see which code runs in Azure.
