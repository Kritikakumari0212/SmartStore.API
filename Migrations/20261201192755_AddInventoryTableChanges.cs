using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartStore.API.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryTableChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Inventory_ProductId",
                table: "Kritika_Inventory",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Kritika_Inventory_Kritika_Products_ProductId",
                table: "Kritika_Inventory",
                column: "ProductId",
                principalTable: "Kritika_Products",
                principalColumn: "ProductId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Kritika_Inventory_Kritika_Stores_StoreId",
                table: "Kritika_Inventory",
                column: "StoreId",
                principalTable: "Kritika_Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kritika_Inventory_Kritika_Products_ProductId",
                table: "Kritika_Inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_Kritika_Inventory_Kritika_Stores_StoreId",
                table: "Kritika_Inventory");

            migrationBuilder.DropIndex(
                name: "IX_Kritika_Inventory_ProductId",
                table: "Kritika_Inventory");
        }
    }
}
