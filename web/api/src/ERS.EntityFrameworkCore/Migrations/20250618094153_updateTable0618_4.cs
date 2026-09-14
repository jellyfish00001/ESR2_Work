using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0618_4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expense_senario_extra_steps");

            migrationBuilder.CreateTable(
                name: "extra_steps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟名稱"),
                    position = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟位置"),
                    approver_emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "簽核人員工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員姓名"),
                    approver_name_a = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員別名"),
                    senario_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "報銷情景ID"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_extra_steps", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "extra_steps_idx_senarioid",
                table: "extra_steps",
                column: "senario_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "extra_steps");

            migrationBuilder.CreateTable(
                name: "expense_senario_extra_steps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    approver_emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "簽核人員工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員姓名"),
                    approver_name_a = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員別名"),
                    name = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟名稱"),
                    position = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟位置"),
                    senario_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "報銷情景ID"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expense_senario_extra_steps", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "expense_senario_extra_steps_idx_senarioid",
                table: "expense_senario_extra_steps",
                column: "senario_id");
        }
    }
}
