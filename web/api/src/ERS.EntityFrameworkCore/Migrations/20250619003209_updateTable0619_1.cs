using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0619_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "additional_approval_steps");

            migrationBuilder.DropColumn(
                name: "company",
                table: "bd_expense_senario");

            migrationBuilder.CreateTable(
                name: "expense_senario_extra_steps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    exp_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "費用代碼"),
                    name = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟名稱"),
                    position = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟位置"),
                    approver_emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "簽核人員工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員姓名"),
                    approver_name_a = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員別名"),
                    bdexp_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "bdexp table FK"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expense_senario_extra_steps", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expense_senario_extra_steps");

            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "bd_expense_senario",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "additional_approval_steps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    approver_emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "簽核人員工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員姓名"),
                    approver_name_a = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人員別名"),
                    bdexp_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "bdexp table FK"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    exp_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "費用代碼"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    name = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟名稱"),
                    position = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "步驟位置")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_additional_approval_steps", x => x.Id);
                });
        }
    }
}
