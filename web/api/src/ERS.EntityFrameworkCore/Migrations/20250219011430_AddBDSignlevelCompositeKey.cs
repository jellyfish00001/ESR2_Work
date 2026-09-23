using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddBDSignlevelCompositeKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_signlevel",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司別"),
                    item = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false, comment: "呈核項目"),
                    signlevel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "簽核層級"),
                    money = table.Column<decimal>(type: "numeric(20,4)", nullable: false, comment: "簽核金額"),
                    currency = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "幣別"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_signlevel", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_signlevel");
        }
    }
}
