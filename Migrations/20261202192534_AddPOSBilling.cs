using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartStore.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPOSBilling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kritika_Bills",
                columns: table => new
                {
                    BillId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_Bills", x => x.BillId);
                    table.ForeignKey(
                        name: "FK_Kritika_Bills_Kritika_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Kritika_Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kritika_Bills_Kritika_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Kritika_Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_Carts",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_Carts", x => x.CartId);
                    table.ForeignKey(
                        name: "FK_Kritika_Carts_Kritika_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Kritika_Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kritika_Carts_Kritika_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Kritika_Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_BillItems",
                columns: table => new
                {
                    BillItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BillId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_BillItems", x => x.BillItemId);
                    table.ForeignKey(
                        name: "FK_Kritika_BillItems_Kritika_Bills_BillId",
                        column: x => x.BillId,
                        principalTable: "Kritika_Bills",
                        principalColumn: "BillId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kritika_BillItems_Kritika_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Kritika_Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_CartItems",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_Kritika_CartItems_Kritika_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Kritika_Carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kritika_CartItems_Kritika_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Kritika_Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_BillItems_BillId",
                table: "Kritika_BillItems",
                column: "BillId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_BillItems_ProductId",
                table: "Kritika_BillItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Bills_InvoiceNumber",
                table: "Kritika_Bills",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Bills_StoreId",
                table: "Kritika_Bills",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Bills_UserId",
                table: "Kritika_Bills",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_CartItems_CartId_ProductId",
                table: "Kritika_CartItems",
                columns: new[] { "CartId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_CartItems_ProductId",
                table: "Kritika_CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Carts_StoreId_UserId",
                table: "Kritika_Carts",
                columns: new[] { "StoreId", "UserId" },
                unique: true,
                filter: "[Status] = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Carts_UserId",
                table: "Kritika_Carts",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kritika_BillItems");

            migrationBuilder.DropTable(
                name: "Kritika_CartItems");

            migrationBuilder.DropTable(
                name: "Kritika_Bills");

            migrationBuilder.DropTable(
                name: "Kritika_Carts");
        }
    }
}
