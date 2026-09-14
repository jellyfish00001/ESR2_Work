using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_company_category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_category = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "公司别"),
                    company_desc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "公司名称"),
                    company_sap = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Sap公司代码"),
                    stwit = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "缩写"),
                    base_currency = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "本位币"),
                    identification_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "纳税人识别号"),
                    income_tax_rate = table.Column<decimal>(type: "numeric", nullable: false, comment: "所得税税率"),
                    vatrate = table.Column<decimal>(type: "numeric", nullable: false, comment: "增值税率"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "状态"),
                    area = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "地区"),
                    time_zone = table.Column<int>(type: "integer", nullable: false, comment: "时区"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_company_category", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "companyCategory_idx",
                table: "bd_company_category",
                column: "company_category");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_company_category");
        }
    }
}
