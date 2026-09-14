using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addColumnToSAPExchRate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "date_fm",
                table: "sap_exch_rate",
                type: "timestamp without time zone",
                nullable: true,
                comment: "有效起始日");

            migrationBuilder.AddColumn<DateTime>(
                name: "date_to",
                table: "sap_exch_rate",
                type: "timestamp without time zone",
                nullable: true,
                comment: "有效终止日");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "date_fm",
                table: "sap_exch_rate");

            migrationBuilder.DropColumn(
                name: "date_to",
                table: "sap_exch_rate");
        }
    }
}
