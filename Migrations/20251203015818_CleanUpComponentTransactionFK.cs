using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryProduction.Migrations
{

    public partial class CleanUpComponentTransactionFK : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Components_ComponentID",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_ComponentID",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ComponentID",
                table: "Transactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ComponentID",
                table: "Transactions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ComponentID",
                table: "Transactions",
                column: "ComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Components_ComponentID",
                table: "Transactions",
                column: "ComponentID",
                principalTable: "Components",
                principalColumn: "ComponentID");
        }
    }
}
