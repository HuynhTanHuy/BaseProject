using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_Liquidations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LiquidationTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromValue = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    ToValue = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Liquidations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentLeaderConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentLeaderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HospitalLeaderConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SendingToTheMinistryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MinistryApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CouncilEstablishmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValuationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HandoverDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractLiquidationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LiquidationCouncil = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    LiquidationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_Liquidations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Liquidations_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Liquidations_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Liquidations_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Liquidations_LiquidationTypes_LiquidationTypeId",
                        column: x => x.LiquidationTypeId,
                        principalTable: "LiquidationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Liquidations_Staffs_DepartmentLeaderId",
                        column: x => x.DepartmentLeaderId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LiquidationEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LiquidationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuotePrice = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    SelectedPrice = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    IsHandedOver = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidationEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidationEquipments_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidationEquipments_Liquidations_LiquidationId",
                        column: x => x.LiquidationId,
                        principalTable: "Liquidations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LiquidationFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LiquidationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiquidationFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiquidationFiles_Files_UploadFileId",
                        column: x => x.UploadFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiquidationFiles_Liquidations_LiquidationId",
                        column: x => x.LiquidationId,
                        principalTable: "Liquidations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationEquipments_EquipmentId",
                table: "LiquidationEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationEquipments_LiquidationId",
                table: "LiquidationEquipments",
                column: "LiquidationId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationFiles_LiquidationId",
                table: "LiquidationFiles",
                column: "LiquidationId");

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationFiles_UploadFileId",
                table: "LiquidationFiles",
                column: "UploadFileId");

            migrationBuilder.CreateIndex(
                name: "IX_Liquidations_CreatorId",
                table: "Liquidations",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Liquidations_DeletorId",
                table: "Liquidations",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Liquidations_DepartmentLeaderId",
                table: "Liquidations",
                column: "DepartmentLeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Liquidations_LiquidationTypeId",
                table: "Liquidations",
                column: "LiquidationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Liquidations_UpdatorId",
                table: "Liquidations",
                column: "UpdatorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LiquidationEquipments");

            migrationBuilder.DropTable(
                name: "LiquidationFiles");

            migrationBuilder.DropTable(
                name: "Liquidations");

            migrationBuilder.DropTable(
                name: "LiquidationTypes");
        }
    }
}
