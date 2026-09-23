using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class createbusline1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_busline",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    buslineid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true, comment: "路線id"),
                    type = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "目的類型-上班:N;下班:F;加班:O;公文傳遞:D;接駁:R"),
                    timestamp = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "路線代號"),
                    linename = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "路線名稱"),
                    orderseq = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "排序"),
                    routelink = table.Column<string>(type: "text", nullable: true, comment: "路線鏈接"),
                    deleted = table.Column<string>(type: "text", nullable: true, comment: "是否被刪除"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_busline", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_busline");
        }
    }
}
