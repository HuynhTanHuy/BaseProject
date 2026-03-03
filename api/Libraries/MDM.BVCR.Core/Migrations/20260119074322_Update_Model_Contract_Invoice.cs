using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Model_Contract_Invoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTypes_ContractTypeId",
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
                name: "FK_InvoiceIDetails_ContractDetails_ContractDetailId",
                table: "InvoiceIDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Staffs_StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRequests_StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_BankAccountNumberId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_ContractTypeId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropColumn(
                name: "ContractItemId",
                table: "InvoiceIDetails");

            migrationBuilder.DropColumn(
                name: "BankAccountNumberId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "ContractTypeId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "ContractQuantity",
                table: "ContractDetails");

            migrationBuilder.DropColumn(
                name: "ItemGroup",
                table: "ContractDetails");

            migrationBuilder.DropColumn(
                name: "RequesterId",
                table: "AdvancePaymentRequests");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Contracts",
                newName: "PartnerDisplayName");

            migrationBuilder.AlterColumn<decimal>(
                name: "VATAmount",
                table: "Invoices",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalBeforeVAT",
                table: "Invoices",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAfterVAT",
                table: "Invoices",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssueDate",
                table: "Invoices",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "Invoices",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "InvoiceIDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "InvoiceIDetails",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "InvoiceIDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "InvoiceIDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "Contracts",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<Guid>(
                name: "PaymentMethodId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "PartnerTypeId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "AdvanceAmount",
                table: "Contracts",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<Guid>(
                name: "StatusId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TypeId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "ContractDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<Guid>(
                name: "BiddingPackageDetailId",
                table: "ContractDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "AmountAfterVAT",
                table: "ContractDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ContractDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ContractStatuss",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractStatuss", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRequests_RequesterId",
                table: "PaymentRequests",
                column: "RequesterId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRequests_SupplierBankAccountId",
                table: "PaymentRequests",
                column: "SupplierBankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_StatusId",
                table: "Contracts",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_TypeId",
                table: "Contracts",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AdvancePaymentRequests_SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                column: "SupplierBankAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractStatuss_StatusId",
                table: "Contracts",
                column: "StatusId",
                principalTable: "ContractStatuss",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTypes_TypeId",
                table: "Contracts",
                column: "TypeId",
                principalTable: "ContractTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_SupplierBankAccountId",
                table: "Contracts",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceIDetails_ContractDetails_ContractDetailId",
                table: "InvoiceIDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Staffs_RequesterId",
                table: "PaymentRequests",
                column: "RequesterId",
                principalTable: "Staffs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "PaymentRequests",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractStatuss_StatusId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTypes_TypeId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_PaymentMethods_PaymentMethodId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_SupplierBankAccounts_SupplierBankAccountId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceIDetails_ContractDetails_ContractDetailId",
                table: "InvoiceIDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Staffs_RequesterId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "PaymentRequests");

            migrationBuilder.DropTable(
                name: "ContractStatuss");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRequests_RequesterId",
                table: "PaymentRequests");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRequests_SupplierBankAccountId",
                table: "PaymentRequests");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_StatusId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_TypeId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_AdvancePaymentRequests_SupplierBankAccountId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ContractDetails");

            migrationBuilder.RenameColumn(
                name: "PartnerDisplayName",
                table: "Contracts",
                newName: "Status");

            migrationBuilder.AddColumn<Guid>(
                name: "StaffId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "VATAmount",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalBeforeVAT",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAfterVAT",
                table: "Invoices",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssueDate",
                table: "Invoices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "Invoices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "InvoiceIDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "InvoiceIDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "InvoiceIDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "InvoiceIDetails",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AddColumn<Guid>(
                name: "ContractItemId",
                table: "InvoiceIDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalAmount",
                table: "Contracts",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<Guid>(
                name: "PaymentMethodId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PartnerTypeId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AdvanceAmount",
                table: "Contracts",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AddColumn<Guid>(
                name: "BankAccountNumberId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ContractTypeId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "ContractDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<Guid>(
                name: "BiddingPackageDetailId",
                table: "ContractDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AmountAfterVAT",
                table: "ContractDetails",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AddColumn<decimal>(
                name: "ContractQuantity",
                table: "ContractDetails",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ItemGroup",
                table: "ContractDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequesterId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRequests_StaffId",
                table: "PaymentRequests",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_BankAccountNumberId",
                table: "Contracts",
                column: "BankAccountNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractTypeId",
                table: "Contracts",
                column: "ContractTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTypes_ContractTypeId",
                table: "Contracts",
                column: "ContractTypeId",
                principalTable: "ContractTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_InvoiceIDetails_ContractDetails_ContractDetailId",
                table: "InvoiceIDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Staffs_StaffId",
                table: "PaymentRequests",
                column: "StaffId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }
    }
}
