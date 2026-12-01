using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartStore.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kritika_Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_Stores",
                columns: table => new
                {
                    StoreId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_Stores", x => x.StoreId);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Kritika_Users_Kritika_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Kritika_Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kritika_StoreManagers",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kritika_StoreManagers", x => new { x.UserId, x.StoreId });
                    table.ForeignKey(
                        name: "FK_Kritika_StoreManagers_Kritika_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Kritika_Stores",
                        principalColumn: "StoreId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kritika_StoreManagers_Kritika_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Kritika_Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kritika_Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Store Manager" },
                    { 3, "Customer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Roles_RoleName",
                table: "Kritika_Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_StoreManagers_StoreId",
                table: "Kritika_StoreManagers",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Users_Email",
                table: "Kritika_Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kritika_Users_RoleId",
                table: "Kritika_Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kritika_StoreManagers");

            migrationBuilder.DropTable(
                name: "Kritika_Stores");

            migrationBuilder.DropTable(
                name: "Kritika_Users");

            migrationBuilder.DropTable(
                name: "Kritika_Roles");
        }
    }
}
