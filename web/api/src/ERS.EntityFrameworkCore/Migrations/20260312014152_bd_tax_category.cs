using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class bd_tax_category : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_tax_category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_sap = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "公司代碼"),
                    tax_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "稅金代碼"),
                    tax_category = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "稅金類型"),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "稅金類型描述"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_tax_category", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_tax_category");
        }
    }
}
