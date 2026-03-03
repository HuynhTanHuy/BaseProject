using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class change_name_column_bidding_packege : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NameApprover",
                table: "BiddingPackages",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Approver",
                table: "BiddingPackages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Approver",
                table: "BiddingPackages");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "BiddingPackages",
                newName: "NameApprover");
        }
    }
}
