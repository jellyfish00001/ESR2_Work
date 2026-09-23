using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashUberHeadStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "e_form");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "cash_uber_head",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "状态");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "cash_uber_head");

            migrationBuilder.CreateTable(
                name: "e_form",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formrpt = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    noformat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    syscode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    valid = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form", x => x.Id);
                });
        }
    }
}
