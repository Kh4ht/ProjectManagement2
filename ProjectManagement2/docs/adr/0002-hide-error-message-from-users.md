# 0002. Hide internal error messages from API clients

Status: Accepted (2026-12-19)

## Context
Exception messages expose internal details such as table names, constraint names, and SQL. Returning them to clients leaks our schema, and clients can't act on them anyway.

## Decision
- Unexpected errors return HTTP 500 with a generic message (`ResponseMsg.C500`).
- Expected failures (not found, conflict, validation) return their own clear message with the proper status code.

## Consequences
- Clients can't see why an unexpected error happened. Developers must check the server logs.
- If clients need to know about a specific failure, handle it explicitly instead of exposing the raw message.

## Alternatives considered
