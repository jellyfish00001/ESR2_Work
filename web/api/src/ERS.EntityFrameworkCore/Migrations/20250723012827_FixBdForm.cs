using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class FixBdForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "form_name",
                table: "bd_form",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                comment: "單據名稱 (TW)",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "单据名称");

            migrationBuilder.AddColumn<string>(
                name: "form_name_cs",
                table: "bd_form",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "單據名稱 (CS)");

            migrationBuilder.AddColumn<string>(
                name: "form_name_en",
                table: "bd_form",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "單據名稱 (EN)");

            migrationBuilder.AddColumn<string>(
                name: "form_name_es",
                table: "bd_form",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "單據名稱 (ES)");

            migrationBuilder.AddColumn<string>(
                name: "form_name_vn",
                table: "bd_form",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "單據名稱 (VN)");

            migrationBuilder.AddColumn<string>(
                name: "form_name_zhcn",
                table: "bd_form",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "單據名稱 (CN)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "form_name_cs",
                table: "bd_form");

            migrationBuilder.DropColumn(
                name: "form_name_en",
                table: "bd_form");

            migrationBuilder.DropColumn(
                name: "form_name_es",
                table: "bd_form");

            migrationBuilder.DropColumn(
                name: "form_name_vn",
                table: "bd_form");

            migrationBuilder.DropColumn(
                name: "form_name_zhcn",
                table: "bd_form");

            migrationBuilder.AlterColumn<string>(
                name: "form_name",
                table: "bd_form",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "单据名称",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "單據名稱 (TW)");
        }
    }
}
