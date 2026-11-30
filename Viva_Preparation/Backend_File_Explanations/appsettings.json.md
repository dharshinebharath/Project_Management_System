# backend.Api/appsettings.json

[Open actual source](../../backend.Api/appsettings.json) · [Study index](../00_START_HERE.md)

## Purpose

Provide base host, DB, JWT and related settings.

## Dependencies, types and declarations

Program accesses configuration by keys; environment overrides are used for deployment. Values for any sensitive sections are omitted here.



## Connections and functions

Program accesses configuration by keys; environment overrides are used for deployment. Values for any sensitive sections are omitted here.

## Code walkthrough

- ConnectionStrings:Default
- Jwt:Issuer
- Jwt:Audience
- Cors:AllowedOrigins
- Logging:LogLevel:Default
- Logging:LogLevel:Microsoft.AspNetCore
- AllowedHosts

This outline keeps setup values and credential-bearing excerpts private.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Which setting names the SQL connection string?** ConnectionStrings:Default.

## Revision

Program accesses configuration by keys; environment overrides are used for deployment. Values for any sensitive sections are omitted here.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
