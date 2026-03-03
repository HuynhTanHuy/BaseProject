using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_MVP_Module_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "PurchaseProposalForms",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<Guid>(
                name: "StaffId",
                table: "PaymentRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "PaymentMethods",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "ContractTypes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BiddingPackageDetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BiddingPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PurchaseProposalFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PlanningMaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiddingPackageDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_BiddingPackages_BiddingPackageId",
                        column: x => x.BiddingPackageId,
                        principalTable: "BiddingPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_PlanningMaterials_PlanningMaterialId",
                        column: x => x.PlanningMaterialId,
                        principalTable: "PlanningMaterials",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackageDetail_PurchaseProposalForms_PurchaseProposalFormId",
                        column: x => x.PurchaseProposalFormId,
                        principalTable: "PurchaseProposalForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRequests_StaffId",
                table: "PaymentRequests",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_BiddingPackageId",
                table: "BiddingPackageDetail",
                column: "BiddingPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_CreatorId",
                table: "BiddingPackageDetail",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_DeletorId",
                table: "BiddingPackageDetail",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_PlanningMaterialId",
                table: "BiddingPackageDetail",
                column: "PlanningMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_PurchaseProposalFormId",
                table: "BiddingPackageDetail",
                column: "PurchaseProposalFormId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageDetail_UpdatorId",
                table: "BiddingPackageDetail",
                column: "UpdatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRequests_Staffs_StaffId",
                table: "PaymentRequests",
                column: "StaffId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRequests_Staffs_StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropTable(
                name: "BiddingPackageDetail");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRequests_StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropColumn(
                name: "StaffId",
                table: "PaymentRequests");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "PaymentMethods");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "ContractTypes");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "PurchaseProposalForms",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
