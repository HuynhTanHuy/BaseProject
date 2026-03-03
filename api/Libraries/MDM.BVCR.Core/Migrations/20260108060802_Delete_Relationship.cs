using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Delete_Relationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialGroups_PurchaseProposalForms_PurchaseProposalFormId",
                table: "MaterialGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceGroups_PurchaseProposalForms_PurchaseProposalFormId",
                table: "ServiceGroups");

            migrationBuilder.DropIndex(
                name: "IX_ServiceGroups_PurchaseProposalFormId",
                table: "ServiceGroups");

            migrationBuilder.DropIndex(
                name: "IX_MaterialGroups_PurchaseProposalFormId",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "PurchaseProposalFormId",
                table: "ServiceGroups");

            migrationBuilder.DropColumn(
                name: "PurchaseProposalFormId",
                table: "MaterialGroups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseProposalFormId",
                table: "ServiceGroups",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseProposalFormId",
                table: "MaterialGroups",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceGroups_PurchaseProposalFormId",
                table: "ServiceGroups",
                column: "PurchaseProposalFormId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialGroups_PurchaseProposalFormId",
                table: "MaterialGroups",
                column: "PurchaseProposalFormId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialGroups_PurchaseProposalForms_PurchaseProposalFormId",
                table: "MaterialGroups",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceGroups_PurchaseProposalForms_PurchaseProposalFormId",
                table: "ServiceGroups",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");
        }
    }
}
