using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_ExpenseGroupId_PurchaseProposalFormDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_ServiceGroups_ServiceGroupId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.RenameColumn(
                name: "ServiceGroupId",
                table: "PurchaseProposalFormDetails",
                newName: "PurchaseProposalFormId1");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalFormDetails_ServiceGroupId",
                table: "PurchaseProposalFormDetails",
                newName: "IX_PurchaseProposalFormDetails_PurchaseProposalFormId1");

            migrationBuilder.AddColumn<Guid>(
                name: "ExpenseGroupId",
                table: "PurchaseProposalFormDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_ExpenseGroupId",
                table: "PurchaseProposalFormDetails",
                column: "ExpenseGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_ExpenseGroups_ExpenseGroupId",
                table: "PurchaseProposalFormDetails",
                column: "ExpenseGroupId",
                principalTable: "ExpenseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_PurchaseProposalForms_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                column: "PurchaseProposalFormId1",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_ExpenseGroups_ExpenseGroupId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_PurchaseProposalForms_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseProposalFormDetails_ExpenseGroupId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropColumn(
                name: "ExpenseGroupId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.RenameColumn(
                name: "PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                newName: "ServiceGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalFormDetails_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                newName: "IX_PurchaseProposalFormDetails_ServiceGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_ServiceGroups_ServiceGroupId",
                table: "PurchaseProposalFormDetails",
                column: "ServiceGroupId",
                principalTable: "ServiceGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
