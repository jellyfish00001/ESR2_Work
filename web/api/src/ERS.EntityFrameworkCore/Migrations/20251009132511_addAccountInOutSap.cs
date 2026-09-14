using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addAccountInOutSap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "accountId",
                table: "outsap_ers_post_message",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "入帐会计");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "accountId",
                table: "outsap_ers_post_message");
        }
    }
}
