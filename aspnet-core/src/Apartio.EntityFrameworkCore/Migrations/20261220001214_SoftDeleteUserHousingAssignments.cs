using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apartio.Migrations;

/// <inheritdoc />
public partial class _20261220001214_SoftDeleteUserHousingAssignments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AppUserHousingAssignments_UserId_HousingId_BlockId_UnitId",
            table: "AppUserHousingAssignments");

        migrationBuilder.AddColumn<bool>(
            name: "IsDeleted",
            table: "AppUserHousingAssignments",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateIndex(
            name: "IX_AppUserHousingAssignments_UserId_HousingId_BlockId_UnitId",
            table: "AppUserHousingAssignments",
            columns: new[] { "UserId", "HousingId", "BlockId", "UnitId" },
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AppUserHousingAssignments_UserId_HousingId_BlockId_UnitId",
            table: "AppUserHousingAssignments");

        migrationBuilder.DropColumn(
            name: "IsDeleted",
            table: "AppUserHousingAssignments");

        migrationBuilder.CreateIndex(
            name: "IX_AppUserHousingAssignments_UserId_HousingId_BlockId_UnitId",
            table: "AppUserHousingAssignments",
            columns: new[] { "UserId", "HousingId", "BlockId", "UnitId" },
            unique: true);
    }
}
