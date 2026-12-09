using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoftwareProjectManagementApp.Migrations;

/// <inheritdoc />
public partial class _20261209204033_AddedProjectIdToContribution : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Contributions_Projects_ProjectId",
            table: "Contributions");

        migrationBuilder.AlterColumn<int>(
            name: "ProjectId",
            table: "Contributions",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Contributions_Projects_ProjectId",
            table: "Contributions",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Contributions_Projects_ProjectId",
            table: "Contributions");

        migrationBuilder.AlterColumn<int>(
            name: "ProjectId",
            table: "Contributions",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddForeignKey(
            name: "FK_Contributions_Projects_ProjectId",
            table: "Contributions",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id");
    }
}
