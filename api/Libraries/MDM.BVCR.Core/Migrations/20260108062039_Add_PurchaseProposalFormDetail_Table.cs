using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_PurchaseProposalFormDetail_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PurchaseProposalFormDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseProposalFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaterialGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConsumableMaterialGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ServiceGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    TechnicalDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_PurchaseProposalFormDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                        column: x => x.ConsumableMaterialGroupId,
                        principalTable: "ConsumableMaterialGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_EquipmentGroups_EquipmentGroupId",
                        column: x => x.EquipmentGroupId,
                        principalTable: "EquipmentGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_MaterialGroups_MaterialGroupId",
                        column: x => x.MaterialGroupId,
                        principalTable: "MaterialGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_PurchaseProposalForms_PurchaseProposalFormId",
                        column: x => x.PurchaseProposalFormId,
                        principalTable: "PurchaseProposalForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalFormDetails_ServiceGroups_ServiceGroupId",
                        column: x => x.ServiceGroupId,
                        principalTable: "ServiceGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_ConsumableMaterialGroupId",
                table: "PurchaseProposalFormDetails",
                column: "ConsumableMaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_CreatorId",
                table: "PurchaseProposalFormDetails",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_DeletorId",
                table: "PurchaseProposalFormDetails",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_EquipmentGroupId",
                table: "PurchaseProposalFormDetails",
                column: "EquipmentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_MaterialGroupId",
                table: "PurchaseProposalFormDetails",
                column: "MaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_PurchaseProposalFormId",
                table: "PurchaseProposalFormDetails",
                column: "PurchaseProposalFormId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_ServiceGroupId",
                table: "PurchaseProposalFormDetails",
                column: "ServiceGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalFormDetails_UpdatorId",
                table: "PurchaseProposalFormDetails",
                column: "UpdatorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseProposalFormDetails");
        }
    }
}
