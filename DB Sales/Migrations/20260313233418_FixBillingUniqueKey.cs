using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class FixBillingUniqueKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SbillErdatBegin_Unique",
                table: "ZVA05Data");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "VbrkVbeln", "VbrpPosnr", "SbillErdatBegin" },
                unique: true,
                filter: "[VbrkVbeln] IS NOT NULL AND [VbrpPosnr] IS NOT NULL AND [SbillErdatBegin] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpPosnr",
                table: "ZVA05Data",
                column: "VbrpPosnr");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin_Unique",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpPosnr",
                table: "ZVA05Data");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SbillErdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "Vbeln", "Posnr", "SbillErdatBegin" },
                unique: true,
                filter: "[Vbeln] IS NOT NULL AND [Posnr] IS NOT NULL AND [SbillErdatBegin] IS NOT NULL");
        }
    }
}
