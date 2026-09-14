using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CreateExpenseDeptAndDataDictionary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "bd_treelevel",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_signlevel",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "公司別");

            migrationBuilder.CreateTable(
                name: "bd_expense_dept",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "部門代碼"),
                    isvirtualdept = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "是否為虛擬部門"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_expense_dept", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "data_dictionary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "類別"),
                    value = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "值"),
                    name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "名稱"),
                    name_zhtw = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "名稱(繁中)"),
                    name_zhcn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "名稱(簡中)"),
                    name_vn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "名稱(越語)"),
                    name_es = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "名稱(西語)"),
                    sort_order = table.Column<int>(type: "integer", nullable: false, comment: "排序序號"),
                    description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "說明"),
                    area = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "地區"),
                    flag1 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "條件因子1"),
                    flag2 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "條件因子2"),
                    flag3 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "條件因子3"),
                    flag4 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "條件因子4"),
                    flag5 = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "條件因子5"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_dictionary", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_expense_dept");

            migrationBuilder.DropTable(
                name: "data_dictionary");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "bd_treelevel",
                type: "text",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_signlevel",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "公司別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);
        }
    }
}
