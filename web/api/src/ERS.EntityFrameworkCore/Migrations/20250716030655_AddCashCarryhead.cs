using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashCarryhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "basecurr",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "companysap",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "docdate",
                table: "cash_carryhead",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "doctyp",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "postkey",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "rate",
                table: "cash_carryhead",
                type: "numeric(10,5)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "reference",
                table: "cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "basecurr",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "companysap",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "docdate",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "doctyp",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "postkey",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "rate",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "reference",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "rno",
                table: "cash_carryhead");
        }
    }
}
