using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class bankinfoADDcurrency : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "currency",
                table: "sub_bankinfo",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "匯率");

            migrationBuilder.AddColumn<string>(
                name: "currency",
                table: "bankinfo",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "匯率");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "currency",
                table: "sub_bankinfo");

            migrationBuilder.DropColumn(
                name: "currency",
                table: "bankinfo");
        }
    }
}
