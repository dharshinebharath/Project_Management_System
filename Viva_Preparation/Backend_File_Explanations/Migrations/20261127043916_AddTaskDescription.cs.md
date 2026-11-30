# backend.Api/Migrations/20261127043916_AddTaskDescription.cs

[Open actual source](../../../backend.Api/Migrations/20261127043916_AddTaskDescription.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Add optional long-form task description.

## Dependencies, types and declarations

Up adds nullable text and Down drops that column. The API later enforces a 5000-character description limit.

- Line 1. **using Microsoft.EntityFrameworkCore.Migrations;** supplies schema migration operations.
- Line 5. **namespace backend.Api.Migrations** supplies groups this file’s declarations.

## Connections and functions

Up adds nullable text and Down drops that column. The API later enforces a 5000-character description limit.

## Code walkthrough

### Declarations (lines 1–29)

Up adds nullable text and Down drops that column. The API later enforces a 5000-character description limit.

~~~csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProjectTasks",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProjectTasks");
        }
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why nullable?** Earlier tasks can remain valid without it.

## Revision

Up adds nullable text and Down drops that column. The API later enforces a 5000-character description limit.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
