# docker-compose.yml

[Open actual source](../../../docker-compose.yml) · [Study index](../../00_START_HERE.md)

## Purpose

Wire SQL Server, API and nginx frontend containers.

## Dependencies, types and declarations

SQL has health/startup coordination. The API gets configuration via environment and depends on SQL. nginx serves the build and forwards API HTTP. Credential values are omitted.



## Connections and functions

SQL has health/startup coordination. The API gets configuration via environment and depends on SQL. nginx serves the build and forwards API HTTP. Credential values are omitted.

## Code walkthrough

- Line 1. services:
- Line 2. sqlserver:
- Line 3. image: mcr.microsoft.com/mssql/server:2022-latest
- Line 4. environment:
- Line 8. ports:
- Line 10. volumes:
- Line 12. healthcheck:
- Line 19. api:
- Line 20. build:
- Line 23. environment:
- Line 30. depends_on:
- Line 31. sqlserver:
- Line 32. condition: service_healthy
- Line 34. frontend:
- Line 35. build:
- Line 38. ports:
- Line 40. depends_on:
- Line 43. volumes:
- Line 44. sqlserver-data:

This outline keeps setup values and credential-bearing excerpts private.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why use service names inside Compose?** Services resolve each other within the Compose network.

## Revision

SQL has health/startup coordination. The API gets configuration via environment and depends on SQL. nginx serves the build and forwards API HTTP. Credential values are omitted.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
