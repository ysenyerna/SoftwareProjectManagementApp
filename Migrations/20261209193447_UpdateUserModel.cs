using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoftwareProjectManagementApp.Migrations;

/// <inheritdoc />
public partial class _20261209193447_UpdateUserModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_Todos",
            table: "Todos");

        migrationBuilder.RenameTable(
            name: "Todos",
            newName: "Users");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Users",
            table: "Users",
            column: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropPrimaryKey(
            name: "PK_Users",
            table: "Users");

        migrationBuilder.RenameTable(
            name: "Users",
            newName: "Todos");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Todos",
            table: "Todos",
            column: "Id");
    }
}
