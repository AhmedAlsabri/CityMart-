using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SOOQ2025.Migrations
{
    public partial class _2025212 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Wholesalers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "IdOrder",
                table: "StatueOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Wholesalers_UserId",
                table: "Wholesalers",
                column: "UserId");

        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wholesalers_AspNetUsers_UserId",
                table: "Wholesalers");

            migrationBuilder.DropIndex(
                name: "IX_Wholesalers_UserId",
                table: "Wholesalers");

            migrationBuilder.DropColumn(
                name: "IdOrder",
                table: "StatueOrders");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Wholesalers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
