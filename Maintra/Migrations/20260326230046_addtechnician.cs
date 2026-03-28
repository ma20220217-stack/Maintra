using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maintra.Migrations
{
    /// <inheritdoc />
    public partial class addtechnician : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Technician_AspNetUsers_ApplicationUserId",
                table: "Technician");

            migrationBuilder.DropForeignKey(
                name: "FK_Technician_Service_serviceId",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_ApplicationUserId",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "ServicId",
                table: "Technician");

            migrationBuilder.RenameColumn(
                name: "serviceId",
                table: "Technician",
                newName: "ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Technician_serviceId",
                table: "Technician",
                newName: "IX_Technician_ServiceId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Technician",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Technician",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Technician",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Technician",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Technician",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Technician",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Rating",
                table: "Technician",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Technician",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "Quote",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TechnicianCoverageArea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicianCoverageArea", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicianCoverageArea_CoverageArea_AreaId",
                        column: x => x.AreaId,
                        principalTable: "CoverageArea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TechnicianCoverageArea_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicianGallery",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicianGallery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicianGallery_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicianProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    About = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicianProfile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicianProfile_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicianService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicianService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicianService_Service_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TechnicianService_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicianSocialLink",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    PlatformName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicianSocialLink", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicianSocialLink_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "userFavoriteTechnician",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TechnicianId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userFavoriteTechnician", x => x.Id);
                    table.ForeignKey(
                        name: "FK_userFavoriteTechnician_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_userFavoriteTechnician_Technician_TechnicianId",
                        column: x => x.TechnicianId,
                        principalTable: "Technician",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Technician_ApplicationUserId",
                table: "Technician",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Technician_City",
                table: "Technician",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Technician_IsActive",
                table: "Technician",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Technician_IsVerified",
                table: "Technician",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_Technician_NationalId",
                table: "Technician",
                column: "NationalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Review_TechnicianId",
                table: "Review",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_Quote_TechnicianId",
                table: "Quote",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianCoverageArea_AreaId",
                table: "TechnicianCoverageArea",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianCoverageArea_TechnicianId",
                table: "TechnicianCoverageArea",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianGallery_TechnicianId",
                table: "TechnicianGallery",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianProfile_TechnicianId",
                table: "TechnicianProfile",
                column: "TechnicianId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianService_ServiceId",
                table: "TechnicianService",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianService_TechnicianId",
                table: "TechnicianService",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicianSocialLink_TechnicianId",
                table: "TechnicianSocialLink",
                column: "TechnicianId");

            migrationBuilder.CreateIndex(
                name: "IX_userFavoriteTechnician_ApplicationUserId",
                table: "userFavoriteTechnician",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_userFavoriteTechnician_TechnicianId",
                table: "userFavoriteTechnician",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_Quote_Technician_TechnicianId",
                table: "Quote",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Technician_TechnicianId",
                table: "Review",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Technician_AspNetUsers_ApplicationUserId",
                table: "Technician",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technician_Service_ServiceId",
                table: "Technician",
                column: "ServiceId",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Quote_Technician_TechnicianId",
                table: "Quote");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Technician_TechnicianId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Technician_AspNetUsers_ApplicationUserId",
                table: "Technician");

            migrationBuilder.DropForeignKey(
                name: "FK_Technician_Service_ServiceId",
                table: "Technician");

            migrationBuilder.DropTable(
                name: "TechnicianCoverageArea");

            migrationBuilder.DropTable(
                name: "TechnicianGallery");

            migrationBuilder.DropTable(
                name: "TechnicianProfile");

            migrationBuilder.DropTable(
                name: "TechnicianService");

            migrationBuilder.DropTable(
                name: "TechnicianSocialLink");

            migrationBuilder.DropTable(
                name: "userFavoriteTechnician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_ApplicationUserId",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_City",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_IsActive",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_IsVerified",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Technician_NationalId",
                table: "Technician");

            migrationBuilder.DropIndex(
                name: "IX_Review_TechnicianId",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Quote_TechnicianId",
                table: "Quote");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "Quote");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                table: "Technician",
                newName: "serviceId");

            migrationBuilder.RenameIndex(
                name: "IX_Technician_ServiceId",
                table: "Technician",
                newName: "IX_Technician_serviceId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<int>(
                name: "ServicId",
                table: "Technician",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Technician_ApplicationUserId",
                table: "Technician",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Technician_AspNetUsers_ApplicationUserId",
                table: "Technician",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Technician_Service_serviceId",
                table: "Technician",
                column: "serviceId",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
