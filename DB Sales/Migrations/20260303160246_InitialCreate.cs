using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Calendar2026",
                columns: table => new
                {
                    FullDate = table.Column<DateTime>(type: "date", nullable: false),
                    MonthNumber = table.Column<int>(type: "int", nullable: false),
                    MonthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DayNumber = table.Column<int>(type: "int", nullable: true),
                    WeekNumber = table.Column<int>(type: "int", nullable: true),
                    WeekOfMonth = table.Column<int>(type: "int", nullable: true),
                    DayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DayOfWeekNumber = table.Column<int>(type: "int", nullable: true),
                    QuarterNumber = table.Column<int>(type: "int", nullable: true),
                    IsWeekend = table.Column<bool>(type: "bit", nullable: true),
                    IsHoliday = table.Column<bool>(type: "bit", nullable: true),
                    Pres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calendar2026", x => x.FullDate);
                });

            migrationBuilder.CreateTable(
                name: "SoficoCosmetics",
                columns: table => new
                {
                    Customer = table.Column<string>(type: "nvarchar(510)", maxLength: 510, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(510)", maxLength: 510, nullable: true),
                    DistributionChannel = table.Column<string>(name: "Distribution Channel", type: "nvarchar(510)", maxLength: 510, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoficoCosmetics", x => x.Customer);
                });

            migrationBuilder.CreateTable(
                name: "SyncProgress",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProcessedRecords = table.Column<int>(type: "int", nullable: false),
                    TotalRecords = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncProgress", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Target02",
                columns: table => new
                {
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersNo = table.Column<string>(name: "Pers#No#", type: "nvarchar(max)", nullable: true),
                    Customer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SOrg = table.Column<string>(name: "SOrg#", type: "nvarchar(max)", nullable: true),
                    DChl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SOff = table.Column<string>(name: "SOff#", type: "nvarchar(max)", nullable: true),
                    Target = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    MONTHT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YEAR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthInt = table.Column<int>(type: "int", nullable: true, computedColumnSql: "TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))", stored: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ZVA05Data",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vbeln = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Posnr = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Kunnr = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SerdatBegin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SerdatEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Vkbur = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    T001wName1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Matnr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Arktx = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VbapMatkl = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    T023tWgbez = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VbrkVbeln = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VbrkFkdat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Erdat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Erzet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Edatu = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Auart = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    AuartT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VbrpWavwr = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    Netwr = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapNetwr = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbrkNetwr = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    Vtweg = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Vbtyp = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    VbakVbtyp = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    TvkbtBezei = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Gbstk = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    VbapSubtot1 = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapSubtot2 = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapSubtot3 = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapSubtot4 = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapSubtot5 = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    VbapKdgrpAna = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BatchId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZVA05Data", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AppUsers",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "Password", "UpdatedAt", "Username" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", "Administrator", true, "admin123", null, "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Username",
                table: "AppUsers",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Calendar2026_FullDate",
                table: "Calendar2026",
                column: "FullDate");

            migrationBuilder.CreateIndex(
                name: "IX_Calendar2026_Year_Month",
                table: "Calendar2026",
                columns: new[] { "YearNumber", "MonthNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_SoficoCosmetics_Distribution Channel",
                table: "SoficoCosmetics",
                column: "Distribution Channel");

            migrationBuilder.CreateIndex(
                name: "IX_SyncProgress_BatchId",
                table: "SyncProgress",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SyncProgress_CreatedAt",
                table: "SyncProgress",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_SyncProgress_Status",
                table: "SyncProgress",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Target02_MonthInt",
                table: "Target02",
                column: "MonthInt");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Auart",
                table: "ZVA05Data",
                column: "Auart");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_BatchId",
                table: "ZVA05Data",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_CreatedAt",
                table: "ZVA05Data",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Erdat",
                table: "ZVA05Data",
                column: "Erdat");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Gbstk",
                table: "ZVA05Data",
                column: "Gbstk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Kunnr",
                table: "ZVA05Data",
                column: "Kunnr");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Matnr",
                table: "ZVA05Data",
                column: "Matnr");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_SerdatBegin",
                table: "ZVA05Data",
                column: "SerdatBegin");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_TvkbtBezei",
                table: "ZVA05Data",
                column: "TvkbtBezei");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbakVbtyp",
                table: "ZVA05Data",
                column: "VbakVbtyp");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbapKdgrpAna",
                table: "ZVA05Data",
                column: "VbapKdgrpAna");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbeln_Posnr_SerdatBegin_Unique",
                table: "ZVA05Data",
                columns: new[] { "Vbeln", "Posnr", "SerdatBegin" },
                unique: true,
                filter: "[Vbeln] IS NOT NULL AND [Posnr] IS NOT NULL AND [SerdatBegin] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkFkdat",
                table: "ZVA05Data",
                column: "VbrkFkdat");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrkVbeln",
                table: "ZVA05Data",
                column: "VbrkVbeln");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbtyp",
                table: "ZVA05Data",
                column: "Vbtyp");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vkbur",
                table: "ZVA05Data",
                column: "Vkbur");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vtweg",
                table: "ZVA05Data",
                column: "Vtweg");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "Calendar2026");

            migrationBuilder.DropTable(
                name: "SoficoCosmetics");

            migrationBuilder.DropTable(
                name: "SyncProgress");

            migrationBuilder.DropTable(
                name: "Target02");

            migrationBuilder.DropTable(
                name: "ZVA05Data");
        }
    }
}
