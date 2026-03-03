using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_BiddingPackageDetail_and_ContractDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcceptanceDetails_ContractDetails_ContractDetailId",
                table: "AcceptanceDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_ContractDetails_BiddingPackageDetailId",
                table: "ContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_AcceptanceDetails_ContractDetailId",
                table: "AcceptanceDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "BiddingPackageDetailId",
                table: "ContractDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractDetails_BiddingPackageDetailId",
                table: "ContractDetails",
                column: "BiddingPackageDetailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcceptanceDetails_ContractDetailId",
                table: "AcceptanceDetails",
                column: "ContractDetailId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AcceptanceDetails_ContractDetails_ContractDetailId",
                table: "AcceptanceDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcceptanceDetails_ContractDetails_ContractDetailId",
                table: "AcceptanceDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_ContractDetails_BiddingPackageDetailId",
                table: "ContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_AcceptanceDetails_ContractDetailId",
                table: "AcceptanceDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "BiddingPackageDetailId",
                table: "ContractDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractDetails_BiddingPackageDetailId",
                table: "ContractDetails",
                column: "BiddingPackageDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AcceptanceDetails_ContractDetailId",
                table: "AcceptanceDetails",
                column: "ContractDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcceptanceDetails_ContractDetails_ContractDetailId",
                table: "AcceptanceDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
