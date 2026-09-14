using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class SendMobileLogTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "send_mobile_log",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    messageid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<decimal>(type: "numeric", maxLength: 20, nullable: false),
                    step = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    signstatus = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    sendreturncode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sendreturnmessage = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sendstatus = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    recallcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    recallmessage = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    recallstatus = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_send_mobile_log", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "send_mobile_log");
        }
    }
}
