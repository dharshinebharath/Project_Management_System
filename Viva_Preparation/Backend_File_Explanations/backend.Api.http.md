# backend.Api/backend.Api.http

[Open actual source](../../backend.Api/backend.Api.http) · [Study index](../00_START_HERE.md)

## Purpose

Include an IDE-friendly weather HTTP request template.

## Dependencies, types and declarations

Sends GET to the template endpoint. The richer Novac workflows are in the Postman collection.



## Connections and functions

Sends GET to the template endpoint. The richer Novac workflows are in the Postman collection.

## Code walkthrough

### Implementation (lines 1–12)

Sends GET to the template endpoint. The richer Novac workflows are in the Postman collection.

~~~http
@backend.Api_HostAddress = http://localhost:5025

GET {{backend.Api_HostAddress}}/openapi/v1.json
Accept: application/json

###

GET {{backend.Api_HostAddress}}/weatherforecast/
Accept: application/json

###
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Does it establish that workflow tests passed?** It contains a manual request definition.

## Revision

Sends GET to the template endpoint. The richer Novac workflows are in the Postman collection.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
