using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addCashAccountCloumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "accountname",
                table: "cash_account_ps",
                type: "character varying(240)",
                maxLength: 240,
                nullable: true,
                comment: "户名");

            migrationBuilder.AddColumn<string>(
                name: "accountname",
                table: "cash_account",
                type: "character varying(240)",
                maxLength: 240,
                nullable: true,
                comment: "户名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "accountname",
                table: "cash_account_ps");

            migrationBuilder.DropColumn(
                name: "accountname",
                table: "cash_account");
        }
    }
}
