using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class deleteEmployee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employee");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    adult = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    atvalid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    calendar = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cardid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cname = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    deptn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    descrshort = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: true),
                    empl_category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    emplid = table.Column<string>(type: "character varying(44)", maxLength: 44, nullable: false),
                    ename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    hdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    l1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    mail = table.Column<string>(type: "character varying(280)", maxLength: 280, nullable: true),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nxtapprove = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    officer_level = table.Column<int>(type: "integer", nullable: false),
                    ot_etime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ot_stime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    otlimit = table.Column<int>(type: "integer", nullable: false),
                    otvalid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    phone = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: true),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    proxy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    proxytime = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rehire_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    supervisor = table.Column<string>(type: "character varying(44)", maxLength: 44, nullable: true),
                    tdate = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    treason = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    udate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    upper_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    userid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "emplid_idx1",
                table: "employee",
                column: "emplid");
        }
    }
}
