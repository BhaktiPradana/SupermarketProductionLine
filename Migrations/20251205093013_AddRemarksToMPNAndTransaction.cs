using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryProduction.Migrations
{

    public partial class AddRemarksToMPNAndTransaction : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "Transactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "ComponentMPNs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "ComponentMPNs");
        }
    }
}
