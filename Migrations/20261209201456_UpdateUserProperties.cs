using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoftwareProjectManagementApp.Migrations;

/// <inheritdoc />
public partial class _20261209201456_UpdateUserProperties : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(
            name: "PasswordHash",
            table: "Users",
            type: "BLOB",
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.AddColumn<byte[]>(
            name: "PasswordSalt",
            table: "Users",
            type: "BLOB",
            nullable: false,
            defaultValue: new byte[0]);

        migrationBuilder.AddColumn<string>(
            name: "Username",
            table: "Users",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PasswordHash",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "PasswordSalt",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Username",
            table: "Users");
    }
}
