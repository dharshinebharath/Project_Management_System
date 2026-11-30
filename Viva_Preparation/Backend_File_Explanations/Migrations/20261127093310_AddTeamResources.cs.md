# backend.Api/Migrations/20261127093310_AddTeamResources.cs

[Open actual source](../../../backend.Api/Migrations/20261127093310_AddTeamResources.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Make project files optionally team-bound.

## Dependencies, types and declarations

Adds Files.TeamId with an index and foreign key to Teams. Down removes the constraint and index before the column.

- Line 1. **using Microsoft.EntityFrameworkCore.Migrations;** supplies schema migration operations.
- Line 5. **namespace backend.Api.Migrations** supplies groups this file’s declarations.

## Connections and functions

Adds Files.TeamId with an index and foreign key to Teams. Down removes the constraint and index before the column.

## Code walkthrough

### Declarations (lines 1–49)

Adds Files.TeamId with an index and foreign key to Teams. Down removes the constraint and index before the column.

~~~csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamResources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "Files",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_TeamId",
                table: "Files",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_Teams_TeamId",
                table: "Files",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Files_Teams_TeamId",
                table: "Files");

            migrationBuilder.DropIndex(
                name: "IX_Files_TeamId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Files");
        }
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Where are the actual bytes?** API Uploads directory.

## Revision

Adds Files.TeamId with an index and foreign key to Teams. Down removes the constraint and index before the column.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
