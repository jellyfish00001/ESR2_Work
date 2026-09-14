using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class removeUnusedTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "e_form_alist");

            migrationBuilder.DropTable(
                name: "e_form_alist_history");

            migrationBuilder.DropTable(
                name: "e_form_auser");

            migrationBuilder.DropTable(
                name: "e_form_contact");

            migrationBuilder.DropTable(
                name: "e_form_flow");

            migrationBuilder.DropTable(
                name: "e_form_proxy");

            migrationBuilder.DropTable(
                name: "e_form_signlog");

            migrationBuilder.AddColumn<string>(
                name: "docno",
                table: "cash_carrydetail",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "docno",
                table: "cash_carrydetail");

            migrationBuilder.CreateTable(
                name: "e_form_alist",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    stepname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_alist", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_alist_history",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    stepname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_alist_history", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_auser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    used = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_auser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_contact",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    chinesecontact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    englisthcontact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    location = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_contact", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_flow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    addsuper = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "add supervisor"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formstart = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    joint = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "joint signature,N:任一簽核人通過就到下一關,Y:所有人都要簽"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nstep = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "next step"),
                    role = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "supervisor role,L1:課級,L2:部級,L3:廠處級,A:?單人,B:接收人,C:移出人,SQL,ALL部?的全部人"),
                    roletype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "supervisor role type,DEPT:部門,EMPLID:工號,BD:BaseData"),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    stepname = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_flow", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_proxy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    proxy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    userid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_proxy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_signlog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    adate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "approval date"),
                    aemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "approval emplid"),
                    aename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    aname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    aremark = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    aresult = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    astepname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isadduser = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Y:add user approval log"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_signlog", x => x.Id);
                });
        }
    }
}
