using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class invoicetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "item",
                table: "cash_detail",
                newName: "seq");

            migrationBuilder.CreateTable(
                name: "invoice",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "明细的item"),
                    item = table.Column<int>(type: "integer", nullable: false, comment: "明细item中的附件item"),
                    invcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    invno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    invdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    taxamount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    oamount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    invstat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    abnormalamount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    taxloss = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    curr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    undertaker = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    abnormal = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否异常报销上传的（Y/N）"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "invoice");

            migrationBuilder.RenameColumn(
                name: "seq",
                table: "cash_detail",
                newName: "item");
        }
    }
}
