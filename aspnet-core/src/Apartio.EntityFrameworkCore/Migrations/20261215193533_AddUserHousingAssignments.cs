using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Apartio.Migrations;

/// <inheritdoc />
public partial class _20261215193533_AddUserHousingAssignments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AppUserHousingAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                HousingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BlockId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUserHousingAssignments", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AppUserHousingAssignments_UserId_HousingId_BlockId_UnitId",
            table: "AppUserHousingAssignments",
            columns: new[] { "UserId", "HousingId", "BlockId", "UnitId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AppUserHousingAssignments");
    }
}
