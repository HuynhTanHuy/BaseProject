using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_BiddingPackageDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_CreatorId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_DeletorId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_UpdatorId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_BiddingPackages_BiddingPackageId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_EquipmentGroups_EquipmentGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_ExpenseGroups_ExpenseGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_MaterialGroups_MaterialGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_PurchaseProposalForms_PurchaseProposalFormId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "ContractDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BiddingPackageDetail",
                table: "BiddingPackageDetail");

            migrationBuilder.DropIndex(
                name: "IX_BiddingPackageDetail_PurchaseProposalFormId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "PurchaseProposalFormId",
                table: "BiddingPackageDetail");

            migrationBuilder.RenameTable(
                name: "BiddingPackageDetail",
                newName: "BiddingPackageDetails");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_UpdatorId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_UpdatorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_MaterialGroupId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_MaterialGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_ExpenseGroupId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_ExpenseGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_EquipmentGroupId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_EquipmentGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_DeletorId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_DeletorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_CreatorId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_CreatorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_ConsumableMaterialGroupId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_ConsumableMaterialGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_BiddingPackageId",
                table: "BiddingPackageDetails",
                newName: "IX_BiddingPackageDetails_BiddingPackageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BiddingPackageDetails",
                table: "BiddingPackageDetails",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_CreatorId",
                table: "BiddingPackageDetails",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_DeletorId",
                table: "BiddingPackageDetails",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_UpdatorId",
                table: "BiddingPackageDetails",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_BiddingPackages_BiddingPackageId",
                table: "BiddingPackageDetails",
                column: "BiddingPackageId",
                principalTable: "BiddingPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                table: "BiddingPackageDetails",
                column: "ConsumableMaterialGroupId",
                principalTable: "ConsumableMaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_EquipmentGroups_EquipmentGroupId",
                table: "BiddingPackageDetails",
                column: "EquipmentGroupId",
                principalTable: "EquipmentGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_ExpenseGroups_ExpenseGroupId",
                table: "BiddingPackageDetails",
                column: "ExpenseGroupId",
                principalTable: "ExpenseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetails_MaterialGroups_MaterialGroupId",
                table: "BiddingPackageDetails",
                column: "MaterialGroupId",
                principalTable: "MaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractDetails_BiddingPackageDetails_BiddingPackageDetailId",
                table: "ContractDetails",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetails_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetails_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_CreatorId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_DeletorId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_AspNetUsers_UpdatorId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_BiddingPackages_BiddingPackageId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_EquipmentGroups_EquipmentGroupId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_ExpenseGroups_ExpenseGroupId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetails_MaterialGroups_MaterialGroupId",
                table: "BiddingPackageDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractDetails_BiddingPackageDetails_BiddingPackageDetailId",
                table: "ContractDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetails_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetails_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BiddingPackageDetails",
                table: "BiddingPackageDetails");

            migrationBuilder.RenameTable(
                name: "BiddingPackageDetails",
                newName: "BiddingPackageDetail");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_UpdatorId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_UpdatorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_MaterialGroupId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_MaterialGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_ExpenseGroupId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_ExpenseGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_EquipmentGroupId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_EquipmentGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_DeletorId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_DeletorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_CreatorId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_CreatorId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_ConsumableMaterialGroupId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_ConsumableMaterialGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetails_BiddingPackageId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_BiddingPackageId");

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseProposalFormId",
                table: "BiddingPackageDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BiddingPackageDetail",
                table: "BiddingPackageDetail",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_PurchaseProposalFormId",
                table: "BiddingPackageDetail",
                column: "PurchaseProposalFormId");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_CreatorId",
                table: "BiddingPackageDetail",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_DeletorId",
                table: "BiddingPackageDetail",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_AspNetUsers_UpdatorId",
                table: "BiddingPackageDetail",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_BiddingPackages_BiddingPackageId",
                table: "BiddingPackageDetail",
                column: "BiddingPackageId",
                principalTable: "BiddingPackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                table: "BiddingPackageDetail",
                column: "ConsumableMaterialGroupId",
                principalTable: "ConsumableMaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_EquipmentGroups_EquipmentGroupId",
                table: "BiddingPackageDetail",
                column: "EquipmentGroupId",
                principalTable: "EquipmentGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_ExpenseGroups_ExpenseGroupId",
                table: "BiddingPackageDetail",
                column: "ExpenseGroupId",
                principalTable: "ExpenseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_MaterialGroups_MaterialGroupId",
                table: "BiddingPackageDetail",
                column: "MaterialGroupId",
                principalTable: "MaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_PurchaseProposalForms_PurchaseProposalFormId",
                table: "BiddingPackageDetail",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "ContractDetails",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
