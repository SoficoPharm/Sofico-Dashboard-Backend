using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddVbrkErdatToZVA05Data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "VbrkErdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkErdat",
                table: "ZVA05Data",
                column: "VbrkErdat");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkErdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkErdat",
                table: "ZVA05Data");
        }
    }
}
