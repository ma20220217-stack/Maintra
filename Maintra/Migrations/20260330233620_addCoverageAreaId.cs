using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maintra.Migrations
{
    /// <inheritdoc />
    public partial class addCoverageAreaId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CoverageAreaId",
                table: "ProviderCoverageArea",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverageAreaId",
                table: "ProviderCoverageArea");
        }
    }
}
