using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectDeadlinesAndExtensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "Projects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OriginalEndDate",
                table: "Projects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [Projects] SET [OriginalEndDate] = [EndDate] WHERE [EndDate] IS NOT NULL;");
            migrationBuilder.Sql("""
                UPDATE [Projects]
                SET [CompletedAt] = (
                    SELECT MAX([History].[CreatedAt])
                    FROM [History]
                    WHERE [History].[ProjectId] = [Projects].[Id]
                      AND [History].[Action] LIKE N'Status changed:%Completed'
                )
                WHERE [Projects].[Status] = 2
                  AND EXISTS (
                    SELECT 1
                    FROM [History]
                    WHERE [History].[ProjectId] = [Projects].[Id]
                      AND [History].[Action] LIKE N'Status changed:%Completed'
                  );
                """);

            migrationBuilder.CreateTable(
                name: "ProjectDeadlineExtensions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    RequestedById = table.Column<int>(type: "int", nullable: false),
                    OriginalDeadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProposedDeadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedById = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectDeadlineExtensions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectDeadlineExtensions_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectDeadlineExtensions_Users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectDeadlineExtensions_Users_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDeadlineExtensions_ProjectId",
                table: "ProjectDeadlineExtensions",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDeadlineExtensions_RequestedById",
                table: "ProjectDeadlineExtensions",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDeadlineExtensions_ReviewedById",
                table: "ProjectDeadlineExtensions",
                column: "ReviewedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectDeadlineExtensions");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "OriginalEndDate",
                table: "Projects");
        }
    }
}
