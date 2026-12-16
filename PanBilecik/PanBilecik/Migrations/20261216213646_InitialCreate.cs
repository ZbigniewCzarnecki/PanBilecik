using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanBilecik.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Wydarzenia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Nazwa = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Miejsce = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false),
                    Data = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    LiczbaBiletow = table.Column<int>(type: "int", nullable: false),
                    Opis = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wydarzenia", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Wydarzenia");
        }
    }
}
