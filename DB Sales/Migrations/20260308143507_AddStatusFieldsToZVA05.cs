using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddStatusFieldsToZVA05 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Abgru",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbgruT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Faksk",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FakskT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GbstaT",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GbstkT",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lfgsa",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LfgsaT",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lfgsk",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LfgskT",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lifsk",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LifskT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkClrst",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "VbrkFksto",
                table: "ZVA05Data",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkRfbsk",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Abgru",
                table: "ZVA05Data",
                column: "Abgru");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Faksk",
                table: "ZVA05Data",
                column: "Faksk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Lfgsa",
                table: "ZVA05Data",
                column: "Lfgsa");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Lfgsk",
                table: "ZVA05Data",
                column: "Lfgsk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Lifsk",
                table: "ZVA05Data",
                column: "Lifsk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkClrst",
                table: "ZVA05Data",
                column: "VbrkClrst");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkFksto",
                table: "ZVA05Data",
                column: "VbrkFksto");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkRfbsk",
                table: "ZVA05Data",
                column: "VbrkRfbsk");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Abgru",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Faksk",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Lfgsa",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Lfgsk",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Lifsk",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkClrst",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkFksto",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkRfbsk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Abgru",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "AbgruT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Faksk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "FakskT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "GbstaT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "GbstkT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Lfgsa",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LfgsaT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Lfgsk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LfgskT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Lifsk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LifskT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkClrst",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkFksto",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkRfbsk",
                table: "ZVA05Data");
        }
    }
}
