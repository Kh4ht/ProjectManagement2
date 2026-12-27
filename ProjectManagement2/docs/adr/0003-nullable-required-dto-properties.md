# 0003. Make required DTO properties nullable

Status: Accepted (2026-12-26)

## Context
Non-nullable value types (`long`, `int`, `double`, `bool`, `DateTime`, etc.) default to a non-null value (`0`, `false`, `DateTime.MinValue`) when a client omits them. Validation attributes like `[Required]` don't catch this because the default value is valid, so the request silently succeeds with a missing required field. Reference types avoid this default, but marking required properties uniformly as nullable keeps DTOs consistent.

## Decision
Properties marked `[Required]` in request DTOs must be nullable, regardless of type:

    [Required]
    public long? BoardListId { get; set; }

    [Required]
    public string? Title { get; set; }

When omitted, the value is `null` and `[Required]` rejects the request with a validation error. Controllers can safely unwrap the value after model validation passes (e.g. `dto.BoardListId.Value` for value types, `dto.Title!` for reference types).

## Consequences
- Missing required fields fail validation instead of falling back to the type's default value.
- Endpoints unwrap nullable types when assigning to non-nullable model properties.
- Applies to all request DTOs and all property types; response DTOs are unaffected.

## Alternatives considered
- Using `[Range]` attributes: only works for numeric types, not `bool` or `DateTime`, and requires knowing a valid range.
- Relying on database constraints: errors surface as 500s instead of clean 400 validation responses.
