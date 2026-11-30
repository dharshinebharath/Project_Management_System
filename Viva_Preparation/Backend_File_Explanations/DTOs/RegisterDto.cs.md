# backend.Api/DTOs/RegisterDto.cs

[Open actual source](../../../backend.Api/DTOs/RegisterDto.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Define an unused registration payload record.

## Dependencies, types and declarations

It holds full name, email, password and designation. UsersController actually uses UserCreateDto, which includes a role. No registration action references RegisterDto.

- Line 1. **namespace backend.Api.DTOs;** supplies groups this file’s declarations.

## Connections and functions

It holds full name, email, password and designation. UsersController actually uses UserCreateDto, which includes a role. No registration action references RegisterDto.

## Code walkthrough

### Namespace and dependencies (lines 1–2)

It holds full name, email, password and designation. UsersController actually uses UserCreateDto, which includes a role. No registration action references RegisterDto.

~~~csharp
namespace backend.Api.DTOs;
~~~


### RegisterDto (lines 3–8)

A positional record creates named contract properties. Enum fields carry numeric statuses, optional fields accept null, and collections represent arrays of related values.

~~~csharp
public record RegisterDto(
    string FullName,
    string Email,
    string Password,
    string Designation
);
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Can a user self-register?** There is no self-registration route in these controllers.

## Revision

It holds full name, email, password and designation. UsersController actually uses UserCreateDto, which includes a role. No registration action references RegisterDto.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
