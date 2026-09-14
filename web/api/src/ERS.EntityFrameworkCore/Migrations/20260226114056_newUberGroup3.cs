using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class newUberGroup3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uber_emp_group",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "員工工號"),
                    deptid = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "部門代碼"),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "site id(例WHQ/WIH/WKH)"),
                    action = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "add/remove"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uber_emp_group", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "uber_emp_group");
        }
    }
}
