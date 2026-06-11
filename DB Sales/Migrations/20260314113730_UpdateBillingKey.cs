using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class UpdateBillingKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin_Unique",
                table: "ZVA05Data");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin",
                table: "ZVA05Data",
                columns: new[] { "VbrkVbeln", "VbrpPosnr", "SbillErdatBegin" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin",
                table: "ZVA05Data");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkVbeln_VbrpPosnr_SbillErdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "VbrkVbeln", "VbrpPosnr", "SbillErdatBegin" },
                unique: true,
                filter: "[VbrkVbeln] IS NOT NULL AND [VbrpPosnr] IS NOT NULL AND [SbillErdatBegin] IS NOT NULL");
        }
    }
}
