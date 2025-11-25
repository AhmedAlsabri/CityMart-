using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SOOQ2025.Migrations
{
    public partial class deletcategroy : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categroys_IdCateg",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Categroys");

            migrationBuilder.DropIndex(
                name: "IX_Products_IdCateg",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IdCateg",
                table: "Products");

            //migrationBuilder.DropColumn(
            //    name: "OrderDetail",
            //    table: "Products");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCateg",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OrderDetail",
                table: "Products",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Categroys",
                columns: table => new
                {
                    IdCateg = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSection = table.Column<int>(type: "int", nullable: true),
                    Imgcat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categroys", x => x.IdCateg);
                    table.ForeignKey(
                        name: "FK_Categroys_Sections_IdSection",
                        column: x => x.IdSection,
                        principalTable: "Sections",
                        principalColumn: "IdSection");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_IdCateg",
                table: "Products",
                column: "IdCateg");

            migrationBuilder.CreateIndex(
                name: "IX_Categroys_IdSection",
                table: "Categroys",
                column: "IdSection");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categroys_IdCateg",
                table: "Products",
                column: "IdCateg",
                principalTable: "Categroys",
                principalColumn: "IdCateg",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
