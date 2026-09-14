using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addbankAbbrColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "bankAbbr",
                table: "combank",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "银行简称");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bankAbbr",
                table: "combank");
        }
    }
}
