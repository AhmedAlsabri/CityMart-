using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SOOQ2025.Migrations
{
    public partial class retrailcategoreis : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCateg",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Categoriess",
                columns: table => new
                {
                    Idcategories = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    catImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    idsections = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoriess", x => x.Idcategories);
                    table.ForeignKey(
                        name: "FK_Categoriess_Sections_idsections",
                        column: x => x.idsections,
                        principalTable: "Sections",
                        principalColumn: "IdSection");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_IdCateg",
                table: "Products",
                column: "IdCateg");

            migrationBuilder.CreateIndex(
                name: "IX_Categoriess_idsections",
                table: "Categoriess",
                column: "idsections");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categoriess_IdCateg",
                table: "Products",
                column: "IdCateg",
                principalTable: "Categoriess",
                principalColumn: "Idcategories",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categoriess_IdCateg",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Categoriess");

            migrationBuilder.DropIndex(
                name: "IX_Products_IdCateg",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IdCateg",
                table: "Products");
        }
    }
}
