using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_BiddingPackageDetailId_PlanningMaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropColumn(
                name: "BiddingPurchaseDetailId",
                table: "PlanningMaterials");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPurchaseDetailId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id");
        }
    }
}
