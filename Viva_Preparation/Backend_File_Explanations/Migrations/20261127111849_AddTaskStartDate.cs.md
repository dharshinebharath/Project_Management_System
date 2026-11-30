# backend.Api/Migrations/20261127111849_AddTaskStartDate.cs

[Open actual source](../../../backend.Api/Migrations/20261127111849_AddTaskStartDate.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Add an optional date-only start date for task scheduling.

## Dependencies, types and declarations

Up adds a date column. Down drops it. TaskCreateDto uses DateOnly? and the action compares with the deadline date.

- Line 1. **using System;** supplies framework or local types.
- Line 2. **using Microsoft.EntityFrameworkCore.Migrations;** supplies schema migration operations.
- Line 6. **namespace backend.Api.Migrations** supplies groups this file’s declarations.

## Connections and functions

Up adds a date column. Down drops it. TaskCreateDto uses DateOnly? and the action compares with the deadline date.

## Code walkthrough

### Declarations (lines 1–30)

Up adds a date column. Down drops it. TaskCreateDto uses DateOnly? and the action compares with the deadline date.

~~~csharp
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskStartDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "StartDate",
                table: "ProjectTasks",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ProjectTasks");
        }
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why use date rather than datetime2?** The start is represented as a calendar date.

## Revision

Up adds a date column. Down drops it. TaskCreateDto uses DateOnly? and the action compares with the deadline date.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
