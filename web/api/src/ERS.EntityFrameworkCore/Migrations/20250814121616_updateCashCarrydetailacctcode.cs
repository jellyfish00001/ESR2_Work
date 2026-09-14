using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashCarrydetailacctcode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "acctcode",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Acct. code (GL Acct), 默認vendor為Z800003",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Acct. code (GL Acct), 默認vendor為Z800003");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "acctcode",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                comment: "Acct. code (GL Acct), 默認vendor為Z800003",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "Acct. code (GL Acct), 默認vendor為Z800003");
        }
    }
}
