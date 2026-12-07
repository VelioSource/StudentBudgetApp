# ADR-010: Secrets

**Status:** Accepted

## Problem

The API needs two secrets: the database connection string and the JWT key. They must not be in Git.

## Decision

- In Visual Studio: User Secrets
- In Docker: a `.env` file (in `.gitignore`)
- In Azure: Key Vault
- In GitHub Actions: a repository secret

In Azure the API reads Key Vault with its managed identity, so there is no extra password needed.

## Result

- No secrets are in the code or in Git.
- If you change a secret in Key Vault, you have to restart the API.
