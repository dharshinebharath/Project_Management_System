# backend.Api/Controllers/WeatherForecastController.cs

[Open actual source](../../../backend.Api/Controllers/WeatherForecastController.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Expose the starter weather endpoint under the root controller route.

## Dependencies, types and declarations

Get maps Enumerable.Range to five random sample rows with DateOnly dates and summary labels. It does not involve AppDbContext.

- Line 1. **using Microsoft.AspNetCore.Mvc;** supplies controller types and route/model-binding attributes.
- Line 3. **namespace backend.Api.Controllers;** supplies groups this file’s declarations.

## Connections and functions

- **Get** GET /WeatherForecast. Roles Public. Input —. Result 200 WeatherForecast[]. Storage No database; random template data. React caller —.
- **Get** (line 15). Return five template records with future DateOnly dates, random temperatures and random summary names.

## Code walkthrough

### Dependencies and class state (lines 1–13)

Get maps Enumerable.Range to five random sample rows with DateOnly dates and summary labels. It does not involve AppDbContext.

~~~csharp
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];
~~~


### Get (lines 14–26)

Return five template records with future DateOnly dates, random temperatures and random summary names.

~~~csharp
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
~~~


## Practical example

The public root endpoint returns five synthetic rows.

## Viva practice

**Is it part of Novac's management workflow?** It is an ASP.NET template example.

## Revision

Get maps Enumerable.Range to five random sample rows with DateOnly dates and summary labels. It does not involve AppDbContext.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
