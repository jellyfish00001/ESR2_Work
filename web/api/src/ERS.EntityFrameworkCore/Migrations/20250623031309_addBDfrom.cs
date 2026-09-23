using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addBDfrom : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_form",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    form_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "单据Code"),
                    form_name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "单据名称"),
                    application_menu_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "填单页面MenuKey"),
                    sign_menu_key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "签核页面MenuKey"),
                    no_format = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "单号格式"),
                    valid = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否启用"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_form", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_form");
        }
    }
}
