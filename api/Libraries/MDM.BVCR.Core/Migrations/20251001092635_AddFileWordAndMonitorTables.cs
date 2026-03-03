using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddFileWordAndMonitorTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FileWords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileWords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonitorDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitorDevices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileWordMonitors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileWordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MonitorDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileWordMonitors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileWordMonitors_FileWords_FileWordId",
                        column: x => x.FileWordId,
                        principalTable: "FileWords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FileWordMonitors_MonitorDevices_MonitorDeviceId",
                        column: x => x.MonitorDeviceId,
                        principalTable: "MonitorDevices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileWordMonitors_FileWordId",
                table: "FileWordMonitors",
                column: "FileWordId");

            migrationBuilder.CreateIndex(
                name: "IX_FileWordMonitors_MonitorDeviceId",
                table: "FileWordMonitors",
                column: "MonitorDeviceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileWordMonitors");

            migrationBuilder.DropTable(
                name: "FileWords");

            migrationBuilder.DropTable(
                name: "MonitorDevices");
        }
    }
}
