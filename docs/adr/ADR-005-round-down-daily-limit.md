# ADR-005: Daily limit rounded down

**Status:** Accepted

## Problem

The documents were not the same about rounding. The business rule says round down, but not every example did that.

## Decision

We follow the business rule: the daily limit is always rounded down to whole cents. This way the student never gets a limit that is higher than the money they have.

Example of 13 October 2026:
- Remaining: 245.50 EUR
- Daily limit: 13.15 EUR
- Left today: 8.65 EUR
- Weekly limit: 74.40 EUR

## Result

The unit tests check these numbers.
