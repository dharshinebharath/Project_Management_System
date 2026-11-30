# backend.Api/WeatherForecast.cs

[Open actual source](../../backend.Api/WeatherForecast.cs) · [Study index](../00_START_HERE.md)

## Purpose

Define the sample endpoint's response model.

## Dependencies, types and declarations

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

- Line 1. **namespace backend.Api;** supplies groups this file’s declarations.

## Connections and functions

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

## Code walkthrough

### Namespace and dependencies (lines 1–2)

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

~~~csharp
namespace backend.Api;
~~~


### WeatherForecast (lines 3–13)

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

~~~csharp
public class WeatherForecast
{
    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

    public string? Summary { get; set; }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Where is it used?** WeatherForecastController populates a sequence of these response objects.

## Revision

Date and TemperatureC are mutable properties. Fahrenheit is calculated as an integer from Celsius, and Summary is optional.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
