using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddPaperTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "companycode",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "companycode",
                table: "bdaccount");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "cash_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "company code; ref. Company.COMPANY_CODE");

            migrationBuilder.CreateTable(
                name: "bd_paper_sign",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_paper_sign", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_paper",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "A（同意）R（拒签）C（取消）P（待签）"),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "签核人"),
                    aemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "实际签核人"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_paper", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_paper_sign");

            migrationBuilder.DropTable(
                name: "e_form_paper");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "cash_head",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "company code; ref. Company.COMPANY_CODE",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "companycode",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "companycode",
                table: "bdaccount",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}
