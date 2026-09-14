using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addTableCompanySite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_company_site",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_category = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "公司别"),
                    company = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "公司"),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false, comment: "工作地"),
                    primary = table.Column<bool>(type: "boolean", nullable: false, comment: "主要公司别")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_company_site", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "companyCategory_idx1",
                table: "bd_company_site",
                column: "company_category");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_company_site");
        }
    }
}
