using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable092201 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "transportation_corp",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    unifiedNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "統一編號"),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "營業人名稱"),
                    usesInvoice = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "使用統一發票"),
                    updateTime = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "資料更新時間"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transportation_corp", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "transportation_corp_idx_unifiedNo",
                table: "transportation_corp",
                column: "unifiedNo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "transportation_corp");
        }
    }
}
