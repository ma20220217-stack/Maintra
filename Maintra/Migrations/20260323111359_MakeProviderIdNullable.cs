using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maintra.Migrations
{
    /// <inheritdoc />
    public partial class MakeProviderIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_provider_ProviderId1",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "ProviderId1",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_provider_ProviderId1",
                table: "AspNetUsers",
                column: "ProviderId1",
                principalTable: "provider",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_provider_ProviderId1",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "ProviderId1",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_provider_ProviderId1",
                table: "AspNetUsers",
                column: "ProviderId1",
                principalTable: "provider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
