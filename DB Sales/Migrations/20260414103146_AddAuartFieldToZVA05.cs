using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddAuartFieldToZVA05 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Auart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Auart",
                table: "ZVA05Data");
        }
    }
}
