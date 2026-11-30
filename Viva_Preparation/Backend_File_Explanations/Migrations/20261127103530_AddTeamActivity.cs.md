# backend.Api/Migrations/20261127103530_AddTeamActivity.cs

[Open actual source](../../../backend.Api/Migrations/20261127103530_AddTeamActivity.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Give History entries a team scope and backfill older activity where a match can be inferred.

## Dependencies, types and declarations

Up adds History.TeamId, uses a SQL backfill, and adds FK/index. The nullable link preserves history when an older row cannot be matched.

- Line 1. **using Microsoft.EntityFrameworkCore.Migrations;** supplies schema migration operations.
- Line 5. **namespace backend.Api.Migrations** supplies groups this file’s declarations.

## Connections and functions

Up adds History.TeamId, uses a SQL backfill, and adds FK/index. The nullable link preserves history when an older row cannot be matched.

## Code walkthrough

### Declarations (lines 1–76)

Up adds History.TeamId, uses a SQL backfill, and adds FK/index. The nullable link preserves history when an older row cannot be matched.

~~~csharp
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "History",
                type: "int",
                nullable: true);

            // Existing task history has only a text description. Associate entries
            // only when every matching task belongs to the same team.
            migrationBuilder.Sql("""
                WITH TeamMatches AS (
                    SELECT history.Id, MIN(task.TeamId) AS TeamId
                    FROM dbo.History AS history
                    INNER JOIN dbo.ProjectTasks AS task ON task.ProjectId = history.ProjectId
                    CROSS JOIN (VALUES
                        (N' created'),
                        (N' status changed to Todo'),
                        (N' status changed to InProgress'),
                        (N' status changed to InReview'),
                        (N' status changed to Completed'),
                        (N' approved'),
                        (N' returned for changes')
                    ) AS suffix(Description)
                    WHERE history.Action COLLATE Latin1_General_100_BIN2 =
                        CONCAT(N'Task ''', task.Title, N'''', suffix.Description) COLLATE Latin1_General_100_BIN2
                    GROUP BY history.Id
                    HAVING COUNT(*) = COUNT(task.TeamId) AND MIN(task.TeamId) = MAX(task.TeamId)
                )
                UPDATE history
                SET TeamId = matches.TeamId
                FROM dbo.History AS history
                INNER JOIN TeamMatches AS matches ON matches.Id = history.Id;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_History_TeamId",
                table: "History",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_History_Teams_TeamId",
                table: "History",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_History_Teams_TeamId",
                table: "History");

            migrationBuilder.DropIndex(
                name: "IX_History_TeamId",
                table: "History");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "History");
        }
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why include TeamId on history?** Role-specific activity queries can test team scope.

## Revision

Up adds History.TeamId, uses a SQL backfill, and adds FK/index. The nullable link preserves history when an older row cannot be matched.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
