using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class stock_summary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "VbepBmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Stock_Summary",
                columns: table => new
                {
                    TOTAL_STOCK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NORMAL = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EXPIRED = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RETAIL = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HOSPITAL = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    COSMETICS = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SD = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TENDER = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MAIN_STORE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RAW_MATERIAL = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EXPIRED_STORE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TRANS_STORE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CONS_STORE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MONTH_NO = table.Column<int>(type: "int", nullable: false),
                    YEAR_NO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "z_collection",
                columns: table => new
                {
                    AMOUNT_IN_BALANCE_TRANSACTION = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DOCUMENT_NUMBER = table.Column<long>(type: "bigint", nullable: true),
                    DOCUMENT_DATE_IN_DOCUMENT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    POSTING_DATE_IN_THE_DOCUMENT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NET_DUE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PLANT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PLANT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GL_ACCOUNT_NUMBER = table.Column<int>(type: "int", nullable: true),
                    GL_ACCOUNT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PROFIT_CENTER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PROFIT_CENTER_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DISTR_CHANNEL_CODE = table.Column<int>(type: "int", nullable: true),
                    DISTR_CHANNEL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OFFSETTING_ACCOUNT_NUMBER = table.Column<long>(type: "bigint", nullable: true),
                    CUSTOMER_NUMBER_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SALES_OFFICE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DIVISION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOCUMENT_TAYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOCDISCPTIONSENG = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOCDISCPTIONSAR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    USERNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ASSIGNMENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SGTXT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEGMENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AUGBL = table.Column<long>(type: "bigint", nullable: true),
                    COLTYPE = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Z_STOCK",
                columns: table => new
                {
                    PLANT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PLANT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STORGELOCATION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STORENAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MATNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MATBF = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MATNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VENDORE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VENDNAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STUTS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BATCH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EXPIRATION = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PRODECTDATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QTY = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MPRICE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WAVRAGE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SSTOCK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STOCK_CHARACTERISTICS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VALUATION_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STOCK_AGE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MONTH_NO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YEAR_NO = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stock_Summary");

            migrationBuilder.DropTable(
                name: "z_collection");

            migrationBuilder.DropTable(
                name: "Z_STOCK");

            migrationBuilder.DropColumn(
                name: "VbepBmeng",
                table: "ZVA05Data");
        }
    }
}
