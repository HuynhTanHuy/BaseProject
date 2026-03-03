using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Staffs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("EAB75E9C-9FCB-414B-9943-F8007C6818BA"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "Staffs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_CreatorId",
                table: "Staffs",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_DeletorId",
                table: "Staffs",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_UpdatorId",
                table: "Staffs",
                column: "UpdatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_AspNetUsers_CreatorId",
                table: "Staffs",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_AspNetUsers_DeletorId",
                table: "Staffs",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_AspNetUsers_UpdatorId",
                table: "Staffs",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_AspNetUsers_CreatorId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_AspNetUsers_DeletorId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_AspNetUsers_UpdatorId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_CreatorId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_DeletorId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_UpdatorId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Staffs");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
