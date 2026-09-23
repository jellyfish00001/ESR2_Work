using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTableVender : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "supplier");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "bd_treelevel",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "bd_vender",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    unifyCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "统一编号"),
                    venderCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "供应商编号"),
                    venderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "供应商名称"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_vender", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "unifyCode_idx",
                table: "bd_vender",
                column: "unifyCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_vender");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "bd_treelevel",
                type: "text",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateTable(
                name: "supplier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    supplierName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "供应商名称"),
                    supplierNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "供应商编号"),
                    unifiedNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "统一编号")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supplier", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "unifiedNo_idx1",
                table: "supplier",
                column: "unifiedNo");
        }
    }
}
