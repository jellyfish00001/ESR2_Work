using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashUberHeadCashUberDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cash_form_uber_detail",
                columns: table => new
                {
                    item = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    form_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    startdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    destination = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    origin = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    amount = table.Column<decimal>(type: "numeric", nullable: true),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    expcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    deptid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_form_uber_detail", x => x.item);
                });

            migrationBuilder.CreateTable(
                name: "cash_form_uber_head",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    form_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    projectcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    business_trip_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    program = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_form_uber_head", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "cash_form_uber_detail_pk",
                table: "cash_form_uber_detail",
                columns: new[] { "rno", "form_code", "item" });

            migrationBuilder.CreateIndex(
                name: "cash_form_uber_head_pk",
                table: "cash_form_uber_head",
                columns: new[] { "rno", "form_code" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cash_form_uber_detail");

            migrationBuilder.DropTable(
                name: "cash_form_uber_head");
        }
    }
}
