# backend.Api/Dockerfile

[Open actual source](../../backend.Api/Dockerfile) · [Study index](../00_START_HERE.md)

## Purpose

Build and run the .NET API image in stages.

## Dependencies, types and declarations

Build stage restores/publishes, and runtime stage runs the published assembly with ASP.NET runtime.



## Connections and functions

Build stage restores/publishes, and runtime stage runs the published assembly with ASP.NET runtime.

## Code walkthrough

### Implementation (lines 1–14)

Build stage restores/publishes, and runtime stage runs the published assembly with ASP.NET runtime.

~~~
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend.Api/backend.Api.csproj backend.Api/
RUN dotnet restore backend.Api/backend.Api.csproj
COPY backend.Api/ backend.Api/
RUN dotnet publish backend.Api/backend.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "backend.Api.dll"]
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why split stages?** The runtime image needs the published binaries, while compiling needs the SDK.

## Revision

Build stage restores/publishes, and runtime stage runs the published assembly with ASP.NET runtime.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
