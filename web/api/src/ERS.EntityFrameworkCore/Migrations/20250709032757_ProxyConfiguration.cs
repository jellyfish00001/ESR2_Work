using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ApprovalProxy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "proxy_configuration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    system = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "系統"),
                    requesid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "被代理人工號"),
                    proxyid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "代理人工號"),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    isproxy = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proxy_configuration", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "proxy_configuration");
        }
    }
}
