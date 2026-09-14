using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifydetailtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "delaydays",
                table: "cash_detail",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "延期天數");

            migrationBuilder.AddColumn<string>(
                name: "delayreason",
                table: "cash_detail",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true,
                comment: "延期原因");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "delaydays",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "delayreason",
                table: "cash_detail");
        }
    }
}
