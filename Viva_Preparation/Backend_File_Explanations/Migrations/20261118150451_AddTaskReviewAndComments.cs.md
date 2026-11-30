# backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs

[Open actual source](../../../backend.Api/Migrations/20261118150451_AddTaskReviewAndComments.cs) · [Study index](../../00_START_HERE.md)

## Purpose

Add due dates, priority, reviewer metadata and task comment storage.

## Dependencies, types and declarations

Up adds columns and TaskComments with a task and author FK, then indexes the relationships. Down removes the additions. The presence of a table provides storage only.

- Line 1. **using System;** supplies framework or local types.
- Line 2. **using Microsoft.EntityFrameworkCore.Migrations;** supplies schema migration operations.
- Line 6. **namespace backend.Api.Migrations** supplies groups this file’s declarations.

## Connections and functions

Up adds columns and TaskComments with a task and author FK, then indexes the relationships. Down removes the additions. The presence of a table provides storage only.

## Code walkthrough

### Declarations (lines 1–123)

Up adds columns and TaskComments with a task and author FK, then indexes the relationships. Down removes the additions. The presence of a table provides storage only.

~~~csharp
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskReviewAndComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "ProjectTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "ProjectTasks",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "ProjectTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReviewedById",
                table: "ProjectTasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TaskComments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskComments_ProjectTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "ProjectTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskComments_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTasks_ReviewedById",
                table: "ProjectTasks",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_AuthorId",
                table: "TaskComments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_TaskId",
                table: "TaskComments",
                column: "TaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectTasks_Users_ReviewedById",
                table: "ProjectTasks",
                column: "ReviewedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectTasks_Users_ReviewedById",
                table: "ProjectTasks");

            migrationBuilder.DropTable(
                name: "TaskComments");

            migrationBuilder.DropIndex(
                name: "IX_ProjectTasks_ReviewedById",
                table: "ProjectTasks");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "ProjectTasks");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ProjectTasks");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "ProjectTasks");

            migrationBuilder.DropColumn(
                name: "ReviewedById",
                table: "ProjectTasks");
        }
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Which default is used for priority?** Normal maps to integer 2.

## Revision

Up adds columns and TaskComments with a task and author FK, then indexes the relationships. Down removes the additions. The presence of a table provides storage only.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
