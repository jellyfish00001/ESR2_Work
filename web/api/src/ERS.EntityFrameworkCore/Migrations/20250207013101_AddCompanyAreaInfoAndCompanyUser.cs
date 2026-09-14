using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCompanyAreaInfoAndCompanyUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "compant_area_info",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司别"),
                    company_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司代码，与员工所属公司代码串，确认此公司代码下的员工可以填哪些公司别"),
                    site = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "工作地，TW相同公司代码下工作地可能不一样，可选公司别也要不一样"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compant_area_info", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "compant_user",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "工号"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司别"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compant_user", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "compant_area_info");

            migrationBuilder.DropTable(
                name: "compant_user");
        }
    }
}
