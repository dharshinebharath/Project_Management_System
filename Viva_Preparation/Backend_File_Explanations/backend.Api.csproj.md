# backend.Api/backend.Api.csproj

[Open actual source](../../backend.Api/backend.Api.csproj) · [Study index](../00_START_HERE.md)

## Purpose

Describe .NET target, compiler settings and NuGet dependencies.

## Dependencies, types and declarations

The Web SDK enables the ASP.NET build conventions. Nullable enables reference checks and implicit usings supplies common namespaces. EF Design is scoped to tooling by PrivateAssets.



## Connections and functions

The Web SDK enables the ASP.NET build conventions. Nullable enables reference checks and implicit usings supplies common namespaces. EF Design is scoped to tooling by PrivateAssets.

## Code walkthrough

### Implementation (lines 1–21)

The Web SDK enables the ASP.NET build conventions. Nullable enables reference checks and implicit usings supplies common namespaces. EF Design is scoped to tooling by PrivateAssets.

~~~xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="BCrypt.Net-Next" Version="4.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.15" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.15" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.15">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.15" />
  </ItemGroup>

</Project>
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**What is the Gradle or Maven analogy?** The project file declares build and dependency metadata.

## Revision

The Web SDK enables the ASP.NET build conventions. Nullable enables reference checks and implicit usings supplies common namespaces. EF Design is scoped to tooling by PrivateAssets.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
