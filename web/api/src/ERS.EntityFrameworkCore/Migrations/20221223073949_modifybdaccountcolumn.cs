using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifybdaccountcolumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "bdaccount",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "Status; Y: available, N: Not available",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldComment: "Status; Y: available, N: Not available");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "bdaccount",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "",
                comment: "Status; Y: available, N: Not available",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "Status; Y: available, N: Not available");
        }
    }
}
