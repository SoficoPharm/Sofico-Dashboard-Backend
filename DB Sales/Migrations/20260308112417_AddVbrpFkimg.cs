using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddVbrpFkimg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "VbrpFkimg",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpFkimg",
                table: "ZVA05Data",
                column: "VbrpFkimg");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpFkimg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpFkimg",
                table: "ZVA05Data");
        }
    }
}
