using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class removeEFormHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "e_form_head");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "e_form_head",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    adduser = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "add user approval,P:之前,N:之後"),
                    apid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "approval link application"),
                    archivestatus = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "archivestatus归档状态 wishare,N:待归档,Y:已归档"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Next approval emplid"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "status;T:temporary storage,P:process,A:approval,R:reject"),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_head", x => x.Id);
                });
        }
    }
}
