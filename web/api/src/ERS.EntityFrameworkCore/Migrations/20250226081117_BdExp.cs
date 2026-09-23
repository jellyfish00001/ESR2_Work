using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class BdExp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description_notice",
                table: "bdexp",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "摘要提示");

            migrationBuilder.AddColumn<string>(
                name: "expdesc",
                table: "bdexp",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "費用描述​");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "description_notice",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "expdesc",
                table: "bdexp");
        }
    }
}
