using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class newUberGroup4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "site",
                table: "uber_group",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true,
                comment: "site",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldNullable: true,
                oldComment: "site");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "site",
                table: "uber_group",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                comment: "site",
                oldClrType: typeof(string),
                oldType: "character varying(60)",
                oldMaxLength: 60,
                oldNullable: true,
                oldComment: "site");
        }
    }
}
