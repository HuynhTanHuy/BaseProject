using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class updaterelationship_Purchase_Bidding_Contract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_PlanningMaterials_PlanningMaterialId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackageDetail_PurchaseProposalForms_PurchaseProposalFormId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_BiddingPackages_Suppliers_SupplierId",
                table: "BiddingPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractDetails_PurchaseProposalForms_PurchaseProposalFormId",
                table: "ContractDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTypes_PaymentMethodId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_Materials_MaterialId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_PurchaseProposalForms_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropIndex(
                name: "IX_BiddingPackages_SupplierId",
                table: "BiddingPackages");

            migrationBuilder.DropColumn(
                name: "PartnerType",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "ItemName",
                table: "ContractDetails");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "BiddingPackages");

            migrationBuilder.RenameColumn(
                name: "PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                newName: "BiddingPackageDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalFormDetails_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                newName: "IX_PurchaseProposalFormDetails_BiddingPackageDetailId");

            migrationBuilder.RenameColumn(
                name: "PurchaseProposalFormId",
                table: "ContractDetails",
                newName: "BiddingPackageDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractDetails_PurchaseProposalFormId",
                table: "ContractDetails",
                newName: "IX_ContractDetails_BiddingPackageDetailId");

            migrationBuilder.RenameColumn(
                name: "PlanningMaterialId",
                table: "BiddingPackageDetail",
                newName: "MaterialGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_PlanningMaterialId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_MaterialGroupId");

            migrationBuilder.AddColumn<bool>(
                name: "IsSigner",
                table: "Staffs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<Guid>(
                name: "MaterialId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPackageDetailId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPurchaseDetailId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MaterialGroupId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsing",
                table: "PaymentMethods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "PaymentMethods",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxCode",
                table: "Hospitals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsing",
                table: "ContractTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ContractTypes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BankAccountNumberId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PartnerTypeId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierBankAccountId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FundingSourceId",
                table: "ContractFundings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "BiddingPackageDetail",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConsumableMaterialGroupId",
                table: "BiddingPackageDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EquipmentGroupId",
                table: "BiddingPackageDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExpenseGroupId",
                table: "BiddingPackageDetail",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "BiddingPackageDetail",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "BiddingPackageDetail",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "BiddingPackageDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalDescription",
                table: "BiddingPackageDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PartnerType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlanningMaterials_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanningMaterials_MaterialGroupId",
                table: "PlanningMaterials",
                column: "MaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_BankAccountNumberId",
                table: "Contracts",
                column: "BankAccountNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractTypeId",
                table: "Contracts",
                column: "ContractTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_PartnerTypeId",
                table: "Contracts",
                column: "PartnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_SupplierBankAccountId",
                table: "Contracts",
                column: "SupplierBankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractFundings_FundingSourceId",
                table: "ContractFundings",
                column: "FundingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_ConsumableMaterialGroupId",
                table: "BiddingPackageDetail",
                column: "ConsumableMaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_EquipmentGroupId",
                table: "BiddingPackageDetail",
                column: "EquipmentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_ExpenseGroupId",
                table: "BiddingPackageDetail",
                column: "ExpenseGroupId");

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
                name: "FK_ContractFundings_FundingSources_FundingSourceId",
                table: "ContractFundings",
                column: "FundingSourceId",
                principalTable: "FundingSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTypes_ContractTypeId",
                table: "Contracts",
                column: "ContractTypeId",
                principalTable: "ContractTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_PartnerType_PartnerTypeId",
                table: "Contracts",
                column: "PartnerTypeId",
                principalTable: "PartnerType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_BankAccountNumberId",
                table: "Contracts",
                column: "BankAccountNumberId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_SupplierBankAccountId",
                table: "Contracts",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_MaterialGroups_MaterialGroupId",
                table: "PlanningMaterials",
                column: "MaterialGroupId",
                principalTable: "MaterialGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_Materials_MaterialId",
                table: "PlanningMaterials",
                column: "MaterialId",
                principalTable: "Materials",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails",
                column: "BiddingPackageDetailId",
                principalTable: "BiddingPackageDetail",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "FK_ContractFundings_FundingSources_FundingSourceId",
                table: "ContractFundings");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTypes_ContractTypeId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_PartnerType_PartnerTypeId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_BankAccountNumberId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_SupplierBankAccountId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_MaterialGroups_MaterialGroupId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_Materials_MaterialId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalFormDetails_BiddingPackageDetail_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails");

            migrationBuilder.DropTable(
                name: "PartnerType");

            migrationBuilder.DropIndex(
                name: "IX_PlanningMaterials_BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropIndex(
                name: "IX_PlanningMaterials_MaterialGroupId",
                table: "PlanningMaterials");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_BankAccountNumberId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_ContractTypeId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_PartnerTypeId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_SupplierBankAccountId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_ContractFundings_FundingSourceId",
                table: "ContractFundings");

            migrationBuilder.DropIndex(
                name: "IX_BiddingPackageDetail_ConsumableMaterialGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropIndex(
                name: "IX_BiddingPackageDetail_EquipmentGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropIndex(
                name: "IX_BiddingPackageDetail_ExpenseGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "IsSigner",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "BiddingPackageDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropColumn(
                name: "BiddingPurchaseDetailId",
                table: "PlanningMaterials");

            migrationBuilder.DropColumn(
                name: "MaterialGroupId",
                table: "PlanningMaterials");

            migrationBuilder.DropColumn(
                name: "IsUsing",
                table: "PaymentMethods");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "PaymentMethods");

            migrationBuilder.DropColumn(
                name: "TaxCode",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "IsUsing",
                table: "ContractTypes");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "ContractTypes");

            migrationBuilder.DropColumn(
                name: "BankAccountNumberId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "PartnerTypeId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "SupplierBankAccountId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "FundingSourceId",
                table: "ContractFundings");

            migrationBuilder.DropColumn(
                name: "Brand",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "ConsumableMaterialGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "EquipmentGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "ExpenseGroupId",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "BiddingPackageDetail");

            migrationBuilder.DropColumn(
                name: "TechnicalDescription",
                table: "BiddingPackageDetail");

            migrationBuilder.RenameColumn(
                name: "BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails",
                newName: "PurchaseProposalFormId1");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalFormDetails_BiddingPackageDetailId",
                table: "PurchaseProposalFormDetails",
                newName: "IX_PurchaseProposalFormDetails_PurchaseProposalFormId1");

            migrationBuilder.RenameColumn(
                name: "BiddingPackageDetailId",
                table: "ContractDetails",
                newName: "PurchaseProposalFormId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractDetails_BiddingPackageDetailId",
                table: "ContractDetails",
                newName: "IX_ContractDetails_PurchaseProposalFormId");

            migrationBuilder.RenameColumn(
                name: "MaterialGroupId",
                table: "BiddingPackageDetail",
                newName: "PlanningMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_BiddingPackageDetail_MaterialGroupId",
                table: "BiddingPackageDetail",
                newName: "IX_BiddingPackageDetail_PlanningMaterialId");

            migrationBuilder.AlterColumn<Guid>(
                name: "MaterialId",
                table: "PlanningMaterials",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartnerType",
                table: "Contracts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemName",
                table: "ContractDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierId",
                table: "BiddingPackages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackages_SupplierId",
                table: "BiddingPackages",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_PlanningMaterials_PlanningMaterialId",
                table: "BiddingPackageDetail",
                column: "PlanningMaterialId",
                principalTable: "PlanningMaterials",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackageDetail_PurchaseProposalForms_PurchaseProposalFormId",
                table: "BiddingPackageDetail",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BiddingPackages_Suppliers_SupplierId",
                table: "BiddingPackages",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractDetails_PurchaseProposalForms_PurchaseProposalFormId",
                table: "ContractDetails",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTypes_PaymentMethodId",
                table: "Contracts",
                column: "PaymentMethodId",
                principalTable: "ContractTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_Materials_MaterialId",
                table: "PlanningMaterials",
                column: "MaterialId",
                principalTable: "Materials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalFormDetails_PurchaseProposalForms_PurchaseProposalFormId1",
                table: "PurchaseProposalFormDetails",
                column: "PurchaseProposalFormId1",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");
        }
    }
}
