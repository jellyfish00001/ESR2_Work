using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class newUberGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UberGroup",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    seq = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "群組編號(G01,G02...)"),
                    group_name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "群組名稱"),
                    sftp = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "SFTP帳號"),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "site"),
                    enable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否啟動"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UberGroup", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UberGroup");
        }
    }
}
