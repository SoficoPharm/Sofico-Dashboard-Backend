using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddLipsCharg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LipsCharg",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LipsCharg",
                table: "ZVA05Data");
        }
    }
}
