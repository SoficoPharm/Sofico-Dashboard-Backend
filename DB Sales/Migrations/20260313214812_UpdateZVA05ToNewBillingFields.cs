using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class UpdateZVA05ToNewBillingFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Abgru",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Auart",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Erdat",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Faksk",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Lifsk",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_TvkbtBezei",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbakVbtyp",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpFkdatAna",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpFkimg",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpPstyv",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vbtyp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Abgru",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "AbgruT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Auart",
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
                name: "EmployeeId",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Erdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Etenr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Ettyp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Faksk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "FakskT",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "FkstkDesc",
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
                name: "Lgort",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Lifsk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LifskT",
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
                name: "LipsCharg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "LipsLfimg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Meins",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "NameKunnr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "NamePernr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Pa0001Ename",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SgtRcat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Shkzg",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Spart",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "SpartT",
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
                name: "VbakVbtyp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbapKbmeng",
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
                name: "VbapSubtot1",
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
                name: "VbrkFkartName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpFkdatAna",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpItemCatName",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpPstyv",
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
                name: "Vstel",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vuntdat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Vwundat",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "Waerk",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "WbstkDesc",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "XpcptKunag",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "XpcptKunnr",
                table: "ZVA05Data");

            migrationBuilder.RenameColumn(
                name: "S22TKNUM",
                table: "ZVA05Data",
                newName: "S22tknum");

            migrationBuilder.RenameColumn(
                name: "S21KNUMA",
                table: "ZVA05Data",
                newName: "S21knuma");

            migrationBuilder.RenameColumn(
                name: "S20RFBSK",
                table: "ZVA05Data",
                newName: "S20rfbsk");

            migrationBuilder.RenameColumn(
                name: "S20REC",
                table: "ZVA05Data",
                newName: "S20rec");

            migrationBuilder.RenameColumn(
                name: "S20PRSFD",
                table: "ZVA05Data",
                newName: "S20prsfd");

            migrationBuilder.RenameColumn(
                name: "S20CLRST",
                table: "ZVA05Data",
                newName: "S20clrst");

            migrationBuilder.RenameColumn(
                name: "S20BZIRK",
                table: "ZVA05Data",
                newName: "S20bzirk");

            migrationBuilder.RenameColumn(
                name: "Zpavw",
                table: "ZVA05Data",
                newName: "Skdgrp");

            migrationBuilder.RenameColumn(
                name: "Zmeng",
                table: "ZVA05Data",
                newName: "TotReturn");

            migrationBuilder.RenameColumn(
                name: "Wmeng",
                table: "ZVA05Data",
                newName: "TotOrder");

            migrationBuilder.RenameColumn(
                name: "VbrpWavwr",
                table: "ZVA05Data",
                newName: "TotInvoices");

            migrationBuilder.RenameColumn(
                name: "VbrkMwsbk",
                table: "ZVA05Data",
                newName: "TotGross");

            migrationBuilder.RenameColumn(
                name: "VbepWmeng",
                table: "ZVA05Data",
                newName: "TotDiscount");

            migrationBuilder.RenameColumn(
                name: "VbepCmeng",
                table: "ZVA05Data",
                newName: "TendrBl");

            migrationBuilder.RenameColumn(
                name: "VbepBmeng",
                table: "ZVA05Data",
                newName: "SdBl");

            migrationBuilder.RenameColumn(
                name: "VbapSubtot6",
                table: "ZVA05Data",
                newName: "RetailBl");

            migrationBuilder.RenameColumn(
                name: "VbapSubtot5",
                table: "ZVA05Data",
                newName: "PrvtHosptlBl");

            migrationBuilder.RenameColumn(
                name: "VbapSubtot4",
                table: "ZVA05Data",
                newName: "ExportBl");

            migrationBuilder.RenameColumn(
                name: "VbapSubtot3",
                table: "ZVA05Data",
                newName: "CosmoBl");

            migrationBuilder.RenameColumn(
                name: "VbapSubtot2",
                table: "ZVA05Data",
                newName: "ClinicBl");

            migrationBuilder.AlterColumn<string>(
                name: "ZsdRbillsReceived",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Werks",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vtweg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VttkShtypName",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VttkRouteName",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vkorg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vbtyp",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrpPrsfd",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkRfbsk",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkFkart",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkBzirkName",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbapSpart",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbapKdgrpAna",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Svtweg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Svkorg",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Sspart",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Lfgsk",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Lfgsa",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Gbstk",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Gbsta",
                table: "ZVA05Data",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AuartT",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Arktx",
                table: "ZVA05Data",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Ernam",
                table: "ZVA05Data",
                column: "Ernam");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Posnr",
                table: "ZVA05Data",
                column: "Posnr");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbeln",
                table: "ZVA05Data",
                column: "Vbeln");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vkorg",
                table: "ZVA05Data",
                column: "Vkorg");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Ernam",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Posnr",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vbeln",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_Vkorg",
                table: "ZVA05Data");

            migrationBuilder.RenameColumn(
                name: "S22tknum",
                table: "ZVA05Data",
                newName: "S22TKNUM");

            migrationBuilder.RenameColumn(
                name: "S21knuma",
                table: "ZVA05Data",
                newName: "S21KNUMA");

            migrationBuilder.RenameColumn(
                name: "S20rfbsk",
                table: "ZVA05Data",
                newName: "S20RFBSK");

            migrationBuilder.RenameColumn(
                name: "S20rec",
                table: "ZVA05Data",
                newName: "S20REC");

            migrationBuilder.RenameColumn(
                name: "S20prsfd",
                table: "ZVA05Data",
                newName: "S20PRSFD");

            migrationBuilder.RenameColumn(
                name: "S20clrst",
                table: "ZVA05Data",
                newName: "S20CLRST");

            migrationBuilder.RenameColumn(
                name: "S20bzirk",
                table: "ZVA05Data",
                newName: "S20BZIRK");

            migrationBuilder.RenameColumn(
                name: "TotReturn",
                table: "ZVA05Data",
                newName: "Zmeng");

            migrationBuilder.RenameColumn(
                name: "TotOrder",
                table: "ZVA05Data",
                newName: "Wmeng");

            migrationBuilder.RenameColumn(
                name: "TotInvoices",
                table: "ZVA05Data",
                newName: "VbrpWavwr");

            migrationBuilder.RenameColumn(
                name: "TotGross",
                table: "ZVA05Data",
                newName: "VbrkMwsbk");

            migrationBuilder.RenameColumn(
                name: "TotDiscount",
                table: "ZVA05Data",
                newName: "VbepWmeng");

            migrationBuilder.RenameColumn(
                name: "TendrBl",
                table: "ZVA05Data",
                newName: "VbepCmeng");

            migrationBuilder.RenameColumn(
                name: "Skdgrp",
                table: "ZVA05Data",
                newName: "Zpavw");

            migrationBuilder.RenameColumn(
                name: "SdBl",
                table: "ZVA05Data",
                newName: "VbepBmeng");

            migrationBuilder.RenameColumn(
                name: "RetailBl",
                table: "ZVA05Data",
                newName: "VbapSubtot6");

            migrationBuilder.RenameColumn(
                name: "PrvtHosptlBl",
                table: "ZVA05Data",
                newName: "VbapSubtot5");

            migrationBuilder.RenameColumn(
                name: "ExportBl",
                table: "ZVA05Data",
                newName: "VbapSubtot4");

            migrationBuilder.RenameColumn(
                name: "CosmoBl",
                table: "ZVA05Data",
                newName: "VbapSubtot3");

            migrationBuilder.RenameColumn(
                name: "ClinicBl",
                table: "ZVA05Data",
                newName: "VbapSubtot2");

            migrationBuilder.AlterColumn<string>(
                name: "ZsdRbillsReceived",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Werks",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vtweg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VttkShtypName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VttkRouteName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vkorg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Vbtyp",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrpPrsfd",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkRfbsk",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkFkart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbrkBzirkName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbapSpart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VbapKdgrpAna",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Svtweg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Svkorg",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Sspart",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Lfgsk",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Lfgsa",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Gbstk",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Gbsta",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AuartT",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Arktx",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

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
                name: "Auart",
                table: "ZVA05Data",
                type: "nvarchar(4)",
                maxLength: 4,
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
                name: "EmployeeId",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Erdat",
                table: "ZVA05Data",
                type: "datetime2",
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
                name: "FkstkDesc",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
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

            migrationBuilder.AddColumn<string>(
                name: "Lgort",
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

            migrationBuilder.AddColumn<string>(
                name: "LipsCharg",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LipsLfimg",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Meins",
                table: "ZVA05Data",
                type: "nvarchar(20)",
                maxLength: 20,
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

            migrationBuilder.AddColumn<string>(
                name: "Pa0001Ename",
                table: "ZVA05Data",
                type: "nvarchar(200)",
                maxLength: 200,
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
                name: "VbakVbtyp",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbapKbmeng",
                table: "ZVA05Data",
                type: "decimal(18,3)",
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

            migrationBuilder.AddColumn<decimal>(
                name: "VbapSubtot1",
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
                name: "VbrkFkartName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VbrpFkdatAna",
                table: "ZVA05Data",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpItemCatName",
                table: "ZVA05Data",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpPstyv",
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
                name: "Vstel",
                table: "ZVA05Data",
                type: "nvarchar(50)",
                maxLength: 50,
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

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Abgru",
                table: "ZVA05Data",
                column: "Abgru");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Auart",
                table: "ZVA05Data",
                column: "Auart");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Erdat",
                table: "ZVA05Data",
                column: "Erdat");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Faksk",
                table: "ZVA05Data",
                column: "Faksk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Lifsk",
                table: "ZVA05Data",
                column: "Lifsk");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_TvkbtBezei",
                table: "ZVA05Data",
                column: "TvkbtBezei");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbakVbtyp",
                table: "ZVA05Data",
                column: "VbakVbtyp");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpFkdatAna",
                table: "ZVA05Data",
                column: "VbrpFkdatAna");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpFkimg",
                table: "ZVA05Data",
                column: "VbrpFkimg");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpPstyv",
                table: "ZVA05Data",
                column: "VbrpPstyv");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_Vbtyp",
                table: "ZVA05Data",
                column: "Vbtyp");
        }
    }
}
