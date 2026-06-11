using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class RenameSerdatToSbillErdat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SerdatBegin_Unique",
                table: "ZVA05Data");

            migrationBuilder.RenameColumn(
                name: "SerdatEnd",
                table: "ZVA05Data",
                newName: "SbillErdatEnd");

            migrationBuilder.RenameColumn(
                name: "SerdatBegin",
                table: "ZVA05Data",
                newName: "SbillErdatBegin");

            migrationBuilder.RenameIndex(
                name: "IX_ZVA05_SerdatBegin",
                table: "ZVA05Data",
                newName: "IX_ZVA05_SbillErdatBegin");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SbillErdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "Vbeln", "Posnr", "SbillErdatBegin" },
                unique: true,
                filter: "[Vbeln] IS NOT NULL AND [Posnr] IS NOT NULL AND [SbillErdatBegin] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SbillErdatBegin_Unique",
                table: "ZVA05Data");

            migrationBuilder.RenameColumn(
                name: "SbillErdatEnd",
                table: "ZVA05Data",
                newName: "SerdatEnd");

            migrationBuilder.RenameColumn(
                name: "SbillErdatBegin",
                table: "ZVA05Data",
                newName: "SerdatBegin");

            migrationBuilder.RenameIndex(
                name: "IX_ZVA05_SbillErdatBegin",
                table: "ZVA05Data",
                newName: "IX_ZVA05_SerdatBegin");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SerdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "Vbeln", "Posnr", "SerdatBegin" },
                unique: true,
                filter: "[Vbeln] IS NOT NULL AND [Posnr] IS NOT NULL AND [SerdatBegin] IS NOT NULL");
        }
    }
}
