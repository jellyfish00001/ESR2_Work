using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class update : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company");

            migrationBuilder.DropIndex(
                name: "bd_company_category_idx_companyCategory",
                table: "bd_company_category");

            migrationBuilder.CreateIndex(
                name: "company_category_idx",
                table: "bd_company_category",
                column: "company");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "company_category_idx",
                table: "bd_company_category");

            migrationBuilder.CreateTable(
                name: "company",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    area = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "地区"),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    companycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "公司"),
                    companydesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名称"),
                    companysap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Calculate the pretax amount"),
                    identificationcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "納稅人識別號"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    skipfin = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Skip the financial sign-off ? Y or N"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    stwit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    taxcode = table.Column<decimal>(type: "numeric(10,2)", nullable: false, comment: "所得稅稅率"),
                    timezone = table.Column<int>(type: "integer", nullable: false, comment: "时区"),
                    unifycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "買受人統編")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "bd_company_category_idx_companyCategory",
                table: "bd_company_category",
                column: "company_category");

            migrationBuilder.CreateIndex(
                name: "company_idx",
                table: "company",
                column: "company");
        }
    }
}
