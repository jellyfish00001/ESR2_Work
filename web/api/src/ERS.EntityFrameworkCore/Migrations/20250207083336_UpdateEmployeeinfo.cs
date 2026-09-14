using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateEmployeeinfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employeeinfo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    bu = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    bg = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    plant = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    location = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nameA = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    hireDt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    salLocationA = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    company = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    deptid = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    upper_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    jobtitleDescr = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    emailid = table.Column<string>(type: "character varying(70)", maxLength: 70, nullable: false),
                    emailAddressA = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phoneA = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    officerLevelA = table.Column<decimal>(type: "numeric", nullable: false),
                    supervisorId = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    treeLevelNum = table.Column<decimal>(type: "numeric", nullable: false),
                    terminationDt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    laborType = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    jobFamily = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    lastUpdtDt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    jobcode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    supvLvlId = table.Column<decimal>(type: "numeric", nullable: true),
                    treeLevel = table.Column<decimal>(type: "numeric", nullable: true),
                    salLocation = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    lastHireDt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employeeinfo", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employeeinfo");
        }
    }
}
