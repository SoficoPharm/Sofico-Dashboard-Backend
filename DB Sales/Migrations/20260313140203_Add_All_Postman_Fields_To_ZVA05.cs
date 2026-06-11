using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class Add_All_Postman_Fields_To_ZVA05 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Audat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Augru",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AugruT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Bmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bstkd",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bstnk",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Charg",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Cmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountPosnr",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DelvIN",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DelvN",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisDeliverStatus",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DispatchDelStat",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ernam",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Etenr",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ettyp",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FkstkDesc",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kbmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kmein",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KonaAbrex",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KonaBotext",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kpein",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ktext",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kursk",
                table: "ZVA05Data",
                type: "decimal(18,5)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kurst",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kwmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lgort",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LikpFkstk",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LikpLfart",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LikpLfdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LikpWbstk",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LipsLfimg",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LipsPosnr",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LipsVbeln",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Mbdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Meins",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameKunag",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameKunnr",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NamePernr",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Netpr",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pa0001Ename",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Parvw",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pernr",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Prsdt",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20BZIRK",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20CLRST",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20PRSFD",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20REC",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20RFBSK",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20fkart",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S20vbeln",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S21KNUMA",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "S22TKNUM",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SerdatBegin",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SerdatEnd",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sernam",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SfkdatBegin",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SfkdatEnd",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SgtRcat",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Shkzg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Skunnr",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Smatkl",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Smatnr",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Spart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpartT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sspart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Svbeln",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Svkbur",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Svkorg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Svtweg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "T151tKtext",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TspatVtext",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TvgrtBezei",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tvrot1Bezei",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vabndat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vaktsch",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VaktschT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vasda",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakKvgr1",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakKvgr2",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakKvgr3",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakKvgr4",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakKvgr5",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbakZsMonth",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbapKbmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapKnumaAg",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbapKwmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapMvgr1",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapMvgr2",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapMvgr3",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapNrabKnumh",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapRoute",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapSpart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbapSubtot6",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbapVgbel",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vbedkue",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vbegdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vbelkue",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbepBmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbepCmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbepWmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdIhrez",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdKdkg1",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdKdkg2",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdKdkg3",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdKdkg4",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdKdkg5",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbkdSdabw",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbpaAdrnr",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbpaKunnr",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkBzirk",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkBzirkName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkFkart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrkFkartName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrkMwsbk",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpCharg",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpItemCatName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwio",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwip",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwir",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwit",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwiv",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwiw",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpPosnr",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpUepos",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpVgbel",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vdemdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Veindat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Venddat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vinsdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vkgrp",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vkorg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VkorgT",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vkuegru",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vkuepar",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vkuesch",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vlauez",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vlaufk",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vlaufz",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vrkme",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vstel",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkAdd01",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VttkDatbg",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VttkDaten",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VttkDptbg",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VttkDpten",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkRoute",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkRouteName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkSdabw",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkShtyp",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkShtypName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkText1",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkTknum",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkUatbg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkUaten",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkUptbg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VttkUpten",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VtwegT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vuntdat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Vwundat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Wadat",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Waerk",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WbstkDesc",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Werks",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Wmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XpcptKunag",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XpcptKunnr",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Zmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Zpavw",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobAppRenInZone",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ZsdMobAppRenZoneDistance",
                table: "ZVA05Data",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobDispatchDispatchBy",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ZsdMobDispatchDispatchDate",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobDispatchDispatchTime",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobDispatchInZone",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobDispatchPernr",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdMobDispatchRejectReason",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ZsdMobDispatchZoneDistance",
                table: "ZVA05Data",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdRbillsReceived",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ZsdRbillsReceivedDate",
                table: "ZVA05Data",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZsdRbillsReceivedNo",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Audat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Augru",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "AugruT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Bmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Bstkd",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Bstnk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Charg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Cmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "CountPosnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "DelvIN",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "DelvN",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "DisDeliverStatus",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "DispatchDelStat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Ernam",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Etenr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Ettyp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "FkstkDesc",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kbmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kmein",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "KonaAbrex",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "KonaBotext",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kpein",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Ktext",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kursk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kurst",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Kwmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Lgort",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LikpFkstk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LikpLfart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LikpLfdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LikpWbstk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LipsLfimg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LipsPosnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LipsVbeln",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Mbdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Meins",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "NameKunag",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "NameKunnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "NamePernr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Netpr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Pa0001Ename",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Parvw",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Pernr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Prsdt",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20BZIRK",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20CLRST",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20PRSFD",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20REC",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20RFBSK",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20fkart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S20vbeln",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S21KNUMA",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "S22TKNUM",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SerdatBegin",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SerdatEnd",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Sernam",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SfkdatBegin",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SfkdatEnd",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SgtRcat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Shkzg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Skunnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Smatkl",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Smatnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Spart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SpartT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Sspart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Svbeln",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Svkbur",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Svkorg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Svtweg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "T151tKtext",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "TspatVtext",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "TvgrtBezei",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Tvrot1Bezei",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vabndat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vaktsch",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VaktschT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vasda",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakKvgr1",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakKvgr2",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakKvgr3",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakKvgr4",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakKvgr5",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbakZsMonth",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapKbmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapKnumaAg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapKwmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapMvgr1",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapMvgr2",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapMvgr3",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapNrabKnumh",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapRoute",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapSpart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapSubtot6",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapVgbel",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vbedkue",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vbegdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vbelkue",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbepBmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbepCmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbepWmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdIhrez",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdKdkg1",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdKdkg2",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdKdkg3",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdKdkg4",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdKdkg5",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbkdSdabw",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbpaAdrnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbpaKunnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkBzirk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkBzirkName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkFkart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkFkartName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrkMwsbk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpCharg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpItemCatName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwio",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwip",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwir",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwit",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwiv",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwiw",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpPosnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpUepos",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpVgbel",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vdemdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Veindat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Venddat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vinsdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vkgrp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vkorg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VkorgT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vkuegru",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vkuepar",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vkuesch",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vlauez",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vlaufk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vlaufz",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vrkme",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vstel",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkAdd01",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkDatbg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkDaten",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkDptbg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkDpten",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkRoute",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkRouteName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkSdabw",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkShtyp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkShtypName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkText1",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkTknum",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkUatbg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkUaten",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkUptbg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VttkUpten",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VtwegT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vuntdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vwundat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Wadat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Waerk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "WbstkDesc",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Werks",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Wmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "XpcptKunag",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "XpcptKunnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Zmeng",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Zpavw",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobAppRenInZone",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobAppRenZoneDistance",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchDispatchBy",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchDispatchDate",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchDispatchTime",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchInZone",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchPernr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchRejectReason",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdMobDispatchZoneDistance",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdRbillsReceived",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdRbillsReceivedDate",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "ZsdRbillsReceivedNo",
                table: "ZVA05Data");
        }
    }
}
