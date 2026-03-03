using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Fix_MaintenanceHitFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra FK đã tồn tại hay chưa trước khi tạo
            migrationBuilder.Sql(@"
IF NOT EXISTS (
    SELECT 1 
    FROM sys.foreign_keys 
    WHERE name = 'FK_MaintenanceHitChecklists_MaintenanceHits_MaintenanceHitId'
)
BEGIN
    ALTER TABLE [MaintenanceHitChecklists] 
    ADD CONSTRAINT [FK_MaintenanceHitChecklists_MaintenanceHits_MaintenanceHitId]
    FOREIGN KEY ([MaintenanceHitId]) REFERENCES [MaintenanceHits]([Id]) 
    ON DELETE NO ACTION
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa FK nếu có
            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1 
    FROM sys.foreign_keys 
    WHERE name = 'FK_MaintenanceHitChecklists_MaintenanceHits_MaintenanceHitId'
)
BEGIN
    ALTER TABLE [MaintenanceHitChecklists]
    DROP CONSTRAINT [FK_MaintenanceHitChecklists_MaintenanceHits_MaintenanceHitId]
END
");
        }
    }
}