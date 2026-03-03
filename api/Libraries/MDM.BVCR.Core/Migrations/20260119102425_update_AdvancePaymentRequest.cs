using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_AdvancePaymentRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Departments_DepartmentId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_PaymentMethods_PaymentMethodId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Staffs_RequesterId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "PaymentRequests");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierBankAccountId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequesterId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "PaymentMethodId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "DepartmentId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "RequesterId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdvancePaymentRequests_RequesterId",
                table: "AdvancePaymentRequests",
                column: "RequesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdvancePaymentRequests_Staffs_RequesterId",
                table: "AdvancePaymentRequests",
                column: "RequesterId",
                principalTable: "Staffs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Departments_DepartmentId",
                table: "PaymentRequests",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_PaymentMethods_PaymentMethodId",
                table: "PaymentRequests",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Staffs_RequesterId",
                table: "PaymentRequests",
                column: "RequesterId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "PaymentRequests",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdvancePaymentRequests_Staffs_RequesterId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Departments_DepartmentId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_PaymentMethods_PaymentMethodId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Staffs_RequesterId",
                table: "PaymentRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "PaymentRequests");

            migrationBuilder.DropIndex(
                name: "IX_AdvancePaymentRequests_RequesterId",
                table: "AdvancePaymentRequests");

            migrationBuilder.DropColumn(
                name: "RequesterId",
                table: "AdvancePaymentRequests");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierBankAccountId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RequesterId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PaymentMethodId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "DepartmentId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "AdvancePaymentRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AdvancePaymentRequests_SupplierBankAccounts_SupplierBankAccountId",
                table: "AdvancePaymentRequests",
                column: "SupplierBankAccountId",
                principalTable: "SupplierBankAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Departments_DepartmentId",
                table: "PaymentRequests",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_PaymentMethods_PaymentMethodId",
                table: "PaymentRequests",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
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
    }
}
