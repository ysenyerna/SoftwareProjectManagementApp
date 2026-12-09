using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoftwareProjectManagementApp.Migrations;

/// <inheritdoc />
public partial class _20261209211322_ChangedDeveloperId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Contributions_Developers_ContributorId",
            table: "Contributions");

        migrationBuilder.DropIndex(
            name: "IX_Contributions_ContributorId",
            table: "Contributions");

        migrationBuilder.RenameColumn(
            name: "ContributorId",
            table: "Contributions",
            newName: "DeveloperId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DeveloperId",
            table: "Contributions",
            newName: "ContributorId");

        migrationBuilder.CreateIndex(
            name: "IX_Contributions_ContributorId",
            table: "Contributions",
            column: "ContributorId");

        migrationBuilder.AddForeignKey(
            name: "FK_Contributions_Developers_ContributorId",
            table: "Contributions",
            column: "ContributorId",
            principalTable: "Developers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
