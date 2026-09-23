using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class EFormAuditReName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "e_form_audit");

            migrationBuilder.CreateTable(
                name: "approval_audit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    auditid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_audit", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_audit");

            migrationBuilder.CreateTable(
                name: "e_form_audit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    auditid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_audit", x => x.Id);
                });
        }
    }
}
