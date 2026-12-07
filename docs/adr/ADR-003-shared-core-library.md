# ADR-003: Core library for the budget rules

**Status:** Accepted (this is a change from the Design)

## Problem

The app and the API both need the same rules, for example the amount check (BR-03) and the password rule (BR-16). If we write them twice, they can give different results.

## Decision

We made an extra project, `StudentBudgetApp.Core`, with:
- `BudgetCalculator` - calculates the daily limit, weekly limit, remaining money and status
- `BudgetValidator` - checks amounts
- `AccountRules` - checks passwords

The app, the API and the tests all use this project.

## Result

- The rules are only written once.
- The unit tests can test the rules directly.
- The Design did not have this project, so this is a small change.
