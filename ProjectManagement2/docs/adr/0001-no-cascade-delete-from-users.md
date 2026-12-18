# 0001. Restrict deletes from Users

Status: Accepted (2026-12-19)

## Context
SQL Server rejects multiple cascade paths from Users to the same table.

## Decision
All FKs to Users use DeleteBehavior.Restrict. Users are soft-deleted, never hard-deleted.

## Consequences
- Deleting a user requires explicit cleanup in code.
- Don't "simplify" these to Cascade; the migration will fail.

## Alternatives considered
- ClientCascade: hides the cost in application code.