using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class emporgchart2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "emp_orgchart",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "查詢部門"),
                    path_to_root = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "上層部門"),
                    cohead_dept = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "cohead部門識別"),
                    managerid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true, comment: "部門主管"),
                    tree_level_num = table.Column<decimal>(type: "numeric(2,0)", nullable: true, comment: "部門層級"),
                    company = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "公司代碼"),
                    descr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true, comment: "部門描述"),
                    en_descr = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true, comment: "部門描述(英文)"),
                    cross_dept_type = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "跨部門報告關係"),
                    parent_deptid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "上層部門代碼"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_orgchart", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emp_orgchart");
        }
    }
}
