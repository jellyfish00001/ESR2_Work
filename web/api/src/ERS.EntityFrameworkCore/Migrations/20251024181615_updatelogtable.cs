using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatelogtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company",
                table: "tosap_log");

            migrationBuilder.DropColumn(
                name: "sapmessage",
                table: "tosap_log");

            migrationBuilder.AddColumn<string>(
                name: "tosapmessage",
                table: "tosap_log",
                type: "text",
                maxLength: 500,
                nullable: true,
                comment: "抛送Sap錯誤訊息");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tosapmessage",
                table: "tosap_log");

            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "tosap_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "sapmessage",
                table: "tosap_log",
                type: "text",
                maxLength: 500,
                nullable: true,
                comment: "SAP入帳對接回傳錯誤訊息");
        }
    }
}
