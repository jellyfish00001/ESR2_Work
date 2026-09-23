using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_charity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_sys_charity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    charity_id = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false, comment: "愛心捐贈碼ID"),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "生效日期"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "狀態 A=有效 / I=無效"),
                    descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "慈善機構名稱"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_charity", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_sys_charity_idx_charity_id",
                table: "ar_sys_charity",
                column: "charity_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_charity");
        }
    }
}
