# backend.Api/Properties/launchSettings.json

[Open actual source](../../../backend.Api/Properties/launchSettings.json) · [Study index](../../00_START_HERE.md)

## Purpose

Supply local IDE/dotnet launch profiles.

## Dependencies, types and declarations

HTTP/HTTPS listening URLs and the Development environment support debugging. The Vite proxy targets the HTTP profile's 5025 port.



## Connections and functions

HTTP/HTTPS listening URLs and the Development environment support debugging. The Vite proxy targets the HTTP profile's 5025 port.

## Code walkthrough

### Implementation (lines 1–24)

HTTP/HTTPS listening URLs and the Development environment support debugging. The Vite proxy targets the HTTP profile's 5025 port.

~~~json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5025",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "https://localhost:7198;http://localhost:5025",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Does this set the container's production port?** The container gets its runtime configuration separately.

## Revision

HTTP/HTTPS listening URLs and the Development environment support debugging. The Vite proxy targets the HTTP profile's 5025 port.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
