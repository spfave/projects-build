using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectsBuild.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207035523_UpdateProjectsTableColumnNames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Recommend",
            table: "pb_projects",
            newName: "recommend");

        migrationBuilder.RenameColumn(
            name: "Rating",
            table: "pb_projects",
            newName: "rating");

        migrationBuilder.RenameColumn(
            name: "Notes",
            table: "pb_projects",
            newName: "notes");

        migrationBuilder.RenameColumn(
            name: "Link",
            table: "pb_projects",
            newName: "link");

        migrationBuilder.RenameColumn(
            name: "Description",
            table: "pb_projects",
            newName: "description");

        migrationBuilder.RenameColumn(
            name: "DateCompleted",
            table: "pb_projects",
            newName: "date_completed");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "recommend",
            table: "pb_projects",
            newName: "Recommend");

        migrationBuilder.RenameColumn(
            name: "rating",
            table: "pb_projects",
            newName: "Rating");

        migrationBuilder.RenameColumn(
            name: "notes",
            table: "pb_projects",
            newName: "Notes");

        migrationBuilder.RenameColumn(
            name: "link",
            table: "pb_projects",
            newName: "Link");

        migrationBuilder.RenameColumn(
            name: "description",
            table: "pb_projects",
            newName: "Description");

        migrationBuilder.RenameColumn(
            name: "date_completed",
            table: "pb_projects",
            newName: "DateCompleted");
    }
}
