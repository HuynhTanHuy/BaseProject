using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class updateApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Hospitals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginTime",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLogoutTime",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoginCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceGroupId",
                table: "Services",
                column: "ServiceGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientServiceEquipments_EquipmentId",
                table: "PatientServiceEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAssignedServices_ServiceId",
                table: "PatientAssignedServices",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientAssignedServices_Services_ServiceId",
                table: "PatientAssignedServices",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientServiceEquipments_Equipments_EquipmentId",
                table: "PatientServiceEquipments",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceGroups_ServiceGroupId",
                table: "Services",
                column: "ServiceGroupId",
                principalTable: "ServiceGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientAssignedServices_Services_ServiceId",
                table: "PatientAssignedServices");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientServiceEquipments_Equipments_EquipmentId",
                table: "PatientServiceEquipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceGroups_ServiceGroupId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_ServiceGroupId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_PatientServiceEquipments_EquipmentId",
                table: "PatientServiceEquipments");

            migrationBuilder.DropIndex(
                name: "IX_PatientAssignedServices_ServiceId",
                table: "PatientAssignedServices");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "LastLoginTime",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastLogoutTime",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LoginCount",
                table: "AspNetUsers");
        }
    }
}
