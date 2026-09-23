using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateEmployeeInfo2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_employeeinfo",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "cdate",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "cuser",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "descr",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "isdeleted",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "mdate",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "muser",
                table: "employeeinfo");

            migrationBuilder.DropColumn(
                name: "upper_dept",
                table: "employeeinfo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_employeeinfo",
                table: "employeeinfo",
                column: "emplid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_employeeinfo",
                table: "employeeinfo");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "employeeinfo",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "cdate",
                table: "employeeinfo",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cuser",
                table: "employeeinfo",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "descr",
                table: "employeeinfo",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isdeleted",
                table: "employeeinfo",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "mdate",
                table: "employeeinfo",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "muser",
                table: "employeeinfo",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "upper_dept",
                table: "employeeinfo",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_employeeinfo",
                table: "employeeinfo",
                column: "Id");
        }
    }
}
