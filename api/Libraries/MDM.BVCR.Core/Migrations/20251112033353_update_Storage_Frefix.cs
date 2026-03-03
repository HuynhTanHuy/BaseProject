using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_Storage_Frefix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoodsDeliveryNotePrefix",
                table: "Storages",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GoodsReceivedNotePrefix",
                table: "Storages",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoodsDeliveryNotePrefix",
                table: "Storages");

            migrationBuilder.DropColumn(
                name: "GoodsReceivedNotePrefix",
                table: "Storages");
        }
    }
}
