# ADR-006: Repeating income and fixed costs

**Status:** Accepted

## Problem

Income and fixed costs can repeat every month. When you change or delete one, the earlier months must stay the same (BR-13).

## Decision

Every income and fixed cost has a `StartMonth` and an `EndMonth`.

If the item repeats and started in an earlier month:
- **Edit:** the old item stops last month and a new item starts this month.
- **Delete:** the item stops last month, but is not removed.

Otherwise the item is just changed or removed.

## Result

- Earlier months always show the same numbers.
- After an edit the item gets a new id.
