using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SOOQ2025.Migrations
{
     //migrationBuilder.DropColumn(
     //        name: "IdUser",
     //        table: "SysUsers");

     //       migrationBuilder.AddColumn<int>(
     //           name: "Id",
     //           table: "SysUsers",
     //           nullable: false,
     //           defaultValue: 0)
     //           .Annotation("SqlServer:Identity", "1, 1");
    public partial class firstmig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chatings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receiver = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MessageState = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chatings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sectors",
                columns: table => new
                {
                    IdSector = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sectors", x => x.IdSector);
                });

            migrationBuilder.CreateTable(
                name: "Supports",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Recive = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneUser = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supports", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SysUsers",
                columns: table => new
                {
                    IdUser = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fullname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConfirmPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SysUsers", x => x.IdUser);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                columns: table => new
                {
                    IdSection = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionImg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdSector = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sections", x => x.IdSection);
                    table.ForeignKey(
                        name: "FK_Sections_Sectors_IdSector",
                        column: x => x.IdSector,
                        principalTable: "Sectors",
                        principalColumn: "IdSector");
                });

            migrationBuilder.CreateTable(
                name: "Retrailers",
                columns: table => new
                {
                    IdRetrail = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Phone = table.Column<int>(type: "int", nullable: false),
                    Nametrading = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    infocard = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contracttrading = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Retrailers", x => x.IdRetrail);
                    table.ForeignKey(
                        name: "FK_Retrailers_SysUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "SysUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "Wholesalers",
                columns: table => new
                {
                    IdWho = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Phone = table.Column<int>(type: "int", nullable: false),
                    Nametrading = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    recordImg = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    IdSector = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wholesalers", x => x.IdWho);
                    table.ForeignKey(
                        name: "FK_Wholesalers_Sectors_IdSector",
                        column: x => x.IdSector,
                        principalTable: "Sectors",
                        principalColumn: "IdSector");
                    table.ForeignKey(
                        name: "FK_Wholesalers_SysUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "SysUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "Categroys",
                columns: table => new
                {
                    IdCateg = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Imgcat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdSection = table.Column<int>(type: "int", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    IdPro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    prodImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descrption = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Unite = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdCateg = table.Column<int>(type: "int", nullable: false),
                    IdWho = table.Column<int>(type: "int", nullable: false),
                    OrderDetail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.IdPro);
                    table.ForeignKey(
                        name: "FK_Products_Categroys_IdCateg",
                        column: x => x.IdCateg,
                        principalTable: "Categroys",
                        principalColumn: "IdCateg",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Wholesalers_IdWho",
                        column: x => x.IdWho,
                        principalTable: "Wholesalers",
                        principalColumn: "IdWho",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    IdOrder = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quentity = table.Column<int>(type: "int", nullable: true),
                    Retrail = table.Column<int>(type: "int", nullable: true),
                    IdRetrail = table.Column<int>(type: "int", nullable: true),
                    IdPro = table.Column<int>(type: "int", nullable: true),
                    Price = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.IdOrder);
                    table.ForeignKey(
                        name: "FK_Orders_Products_IdPro",
                        column: x => x.IdPro,
                        principalTable: "Products",
                        principalColumn: "IdPro");
                    table.ForeignKey(
                        name: "FK_Orders_Retrailers_IdRetrail",
                        column: x => x.IdRetrail,
                        principalTable: "Retrailers",
                        principalColumn: "IdRetrail");
                });

            migrationBuilder.CreateTable(
                name: "StatueOrders",
                columns: table => new
                {
                    IdStatue = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdOrd = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatueOrders", x => x.IdStatue);
                    table.ForeignKey(
                        name: "FK_StatueOrders_Orders_IdOrd",
                        column: x => x.IdOrd,
                        principalTable: "Orders",
                        principalColumn: "IdOrder");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categroys_IdSection",
                table: "Categroys",
                column: "IdSection");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_IdPro",
                table: "Orders",
                column: "IdPro");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_IdRetrail",
                table: "Orders",
                column: "IdRetrail");

            migrationBuilder.CreateIndex(
                name: "IX_Products_IdCateg",
                table: "Products",
                column: "IdCateg");

            migrationBuilder.CreateIndex(
                name: "IX_Products_IdWho",
                table: "Products",
                column: "IdWho");

            migrationBuilder.CreateIndex(
                name: "IX_Retrailers_UserId",
                table: "Retrailers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_IdSector",
                table: "Sections",
                column: "IdSector");

            migrationBuilder.CreateIndex(
                name: "IX_StatueOrders_IdOrd",
                table: "StatueOrders",
                column: "IdOrd");

            migrationBuilder.CreateIndex(
                name: "IX_Wholesalers_IdSector",
                table: "Wholesalers",
                column: "IdSector");

            migrationBuilder.CreateIndex(
                name: "IX_Wholesalers_UserId",
                table: "Wholesalers",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Chatings");

            migrationBuilder.DropTable(
                name: "StatueOrders");

            migrationBuilder.DropTable(
                name: "Supports");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Retrailers");

            migrationBuilder.DropTable(
                name: "Categroys");

            migrationBuilder.DropTable(
                name: "Wholesalers");

            migrationBuilder.DropTable(
                name: "Sections");

            migrationBuilder.DropTable(
                name: "SysUsers");

            migrationBuilder.DropTable(
                name: "Sectors");
        }
    }
}
