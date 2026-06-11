using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBSales.Migrations
{
    public partial class AddVbrpFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "VbrpFkdatAna",
                table: "ZVA05Data",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi1",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi2",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi3",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi4",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi5",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpKzwi6",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpMwsbp",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VbrpNetwr",
                table: "ZVA05Data",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpPrsfd",
                table: "ZVA05Data",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VbrpPstyv",
                table: "ZVA05Data",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpFkdatAna",
                table: "ZVA05Data",
                column: "VbrpFkdatAna");

            migrationBuilder.CreateIndex(
                name: "IX_ZVA05_VbrpPstyv",
                table: "ZVA05Data",
                column: "VbrpPstyv");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpFkdatAna",
                table: "ZVA05Data");

            migrationBuilder.DropIndex(
                name: "IX_ZVA05_VbrpPstyv",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpFkdatAna",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi1",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi2",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi3",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi4",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi5",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpKzwi6",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpMwsbp",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpNetwr",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpPrsfd",
                table: "ZVA05Data");

            migrationBuilder.DropColumn(
                name: "VbrpPstyv",
                table: "ZVA05Data");
        }
    }
}
