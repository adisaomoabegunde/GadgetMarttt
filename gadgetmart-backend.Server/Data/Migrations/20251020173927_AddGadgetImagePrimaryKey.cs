using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gadgetmart_backend.Server.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGadgetImagePrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CATEGORY",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATEGORY", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "GADGET",
                columns: table => new
                {
                    GadgetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GADGET", x => x.GadgetId);
                    table.ForeignKey(
                        name: "FK_GADGET_CATEGORY",
                        column: x => x.CategoryId,
                        principalTable: "CATEGORY",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GadgetImages",
                columns: table => new
                {
                    ImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GadgetId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GadgetImages", x => x.ImageId);
                    table.ForeignKey(
                        name: "FK_GadgetImages_GADGET_GadgetId",
                        column: x => x.GadgetId,
                        principalTable: "GADGET",
                        principalColumn: "GadgetId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GADGET_CategoryId",
                table: "GADGET",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_GadgetImages_GadgetId",
                table: "GadgetImages",
                column: "GadgetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GadgetImages");

            migrationBuilder.DropTable(
                name: "GADGET");

            migrationBuilder.DropTable(
                name: "CATEGORY");
        }
    }
}
