using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addBDContactWindow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_contact_window",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "人員工號"),
                    rolekey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色 Key"),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "人員姓名"),
                    name_a = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "人員英文姓名"),
                    remark = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "備註"),
                    email_address_a = table.Column<string>(type: "character varying(70)", maxLength: 70, nullable: true, comment: "信箱"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_contact_window", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_contact_window");
        }
    }
}
