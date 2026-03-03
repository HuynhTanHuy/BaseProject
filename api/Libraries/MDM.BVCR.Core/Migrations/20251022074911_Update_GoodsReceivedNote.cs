using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_GoodsReceivedNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPackageId",
                table: "GoodsReceivedNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPackageId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_BiddingPackageId",
                table: "GoodsReceivedNotes",
                column: "BiddingPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_BiddingPackageId",
                table: "GoodsDeliveryNotes",
                column: "BiddingPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsDeliveryNotes_BiddingPackages_BiddingPackageId",
                table: "GoodsDeliveryNotes",
                column: "BiddingPackageId",
                principalTable: "BiddingPackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceivedNotes_BiddingPackages_BiddingPackageId",
                table: "GoodsReceivedNotes",
                column: "BiddingPackageId",
                principalTable: "BiddingPackages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoodsDeliveryNotes_BiddingPackages_BiddingPackageId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceivedNotes_BiddingPackages_BiddingPackageId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceivedNotes_BiddingPackageId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsDeliveryNotes_BiddingPackageId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "BiddingPackageId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "BiddingPackageId",
                table: "GoodsDeliveryNotes");
        }
    }
}
