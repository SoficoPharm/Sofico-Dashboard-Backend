using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddGbsta : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Gbsta",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gbsta",
                table: "ZVA05Data");
        }
    }
}
