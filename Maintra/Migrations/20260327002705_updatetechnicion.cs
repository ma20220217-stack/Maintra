using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Maintra.Migrations
{
    /// <inheritdoc />
    public partial class updatetechnicion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Technician_TechnicianId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Technician_AspNetUsers_ApplicationUserId",
                table: "Technician");

            migrationBuilder.DropForeignKey(
                name: "FK_Technician_Service_ServiceId",
                table: "Technician");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianCoverageArea_Technician_TechnicianId",
                table: "TechnicianCoverageArea");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianGallery_Technician_TechnicianId",
                table: "TechnicianGallery");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianProfile_Technician_TechnicianId",
                table: "TechnicianProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianService_Technician_TechnicianId",
                table: "TechnicianService");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianSocialLink_Technician_TechnicianId",
                table: "TechnicianSocialLink");

            migrationBuilder.DropForeignKey(
                name: "FK_userFavoriteTechnician_Technician_TechnicianId",
                table: "userFavoriteTechnician");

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
                name: "IX_Technician_ServiceId",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "NationalId",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Technician");

            migrationBuilder.RenameColumn(
                name: "ProfilePicture",
                table: "Technician",
                newName: "Website");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Technician",
                newName: "Logo");

            migrationBuilder.RenameColumn(
                name: "NationalIdCardPath",
                table: "Technician",
                newName: "Docs");

            migrationBuilder.RenameColumn(
                name: "IsVerified",
                table: "Technician",
                newName: "Status");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "Technician",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TechnicianId",
                table: "AspNetUsers",
                column: "TechnicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Technician_TechnicianId",
                table: "AspNetUsers",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Technician_TechnicianId",
                table: "Review",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianCoverageArea_Technician_TechnicianId",
                table: "TechnicianCoverageArea",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianGallery_Technician_TechnicianId",
                table: "TechnicianGallery",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianProfile_Technician_TechnicianId",
                table: "TechnicianProfile",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianService_Technician_TechnicianId",
                table: "TechnicianService",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianSocialLink_Technician_TechnicianId",
                table: "TechnicianSocialLink",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_userFavoriteTechnician_Technician_TechnicianId",
                table: "userFavoriteTechnician",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Technician_TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Technician_TechnicianId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianCoverageArea_Technician_TechnicianId",
                table: "TechnicianCoverageArea");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianGallery_Technician_TechnicianId",
                table: "TechnicianGallery");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianProfile_Technician_TechnicianId",
                table: "TechnicianProfile");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianService_Technician_TechnicianId",
                table: "TechnicianService");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicianSocialLink_Technician_TechnicianId",
                table: "TechnicianSocialLink");

            migrationBuilder.DropForeignKey(
                name: "FK_userFavoriteTechnician_Technician_TechnicianId",
                table: "userFavoriteTechnician");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TechnicianId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "Technician");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "Technician");

            migrationBuilder.RenameColumn(
                name: "Website",
                table: "Technician",
                newName: "ProfilePicture");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Technician",
                newName: "IsVerified");

            migrationBuilder.RenameColumn(
                name: "Logo",
                table: "Technician",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "Docs",
                table: "Technician",
                newName: "NationalIdCardPath");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "Technician",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Technician",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Technician",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NationalId",
                table: "Technician",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "Technician",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Technician",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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
                name: "IX_Technician_ServiceId",
                table: "Technician",
                column: "ServiceId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianCoverageArea_Technician_TechnicianId",
                table: "TechnicianCoverageArea",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianGallery_Technician_TechnicianId",
                table: "TechnicianGallery",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianProfile_Technician_TechnicianId",
                table: "TechnicianProfile",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianService_Technician_TechnicianId",
                table: "TechnicianService",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicianSocialLink_Technician_TechnicianId",
                table: "TechnicianSocialLink",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_userFavoriteTechnician_Technician_TechnicianId",
                table: "userFavoriteTechnician",
                column: "TechnicianId",
                principalTable: "Technician",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
