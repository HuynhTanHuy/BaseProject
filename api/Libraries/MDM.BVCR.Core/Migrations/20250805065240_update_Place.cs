using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_Place : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Places_Places_ParentId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_ParentId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "DistrictCode",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "DistrictName",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "IsUsing",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Places");

            migrationBuilder.RenameColumn(
                name: "ProvinceCode",
                table: "Places",
                newName: "ProvinceCodeTMS");

            migrationBuilder.RenameColumn(
                name: "Note",
                table: "Places",
                newName: "ProvinceCodeBNV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProvinceCodeTMS",
                table: "Places",
                newName: "ProvinceCode");

            migrationBuilder.RenameColumn(
                name: "ProvinceCodeBNV",
                table: "Places",
                newName: "Note");

            migrationBuilder.AddColumn<string>(
                name: "DistrictCode",
                table: "Places",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DistrictName",
                table: "Places",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsing",
                table: "Places",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Places",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "Places",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_ParentId",
                table: "Places",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Places_ParentId",
                table: "Places",
                column: "ParentId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
