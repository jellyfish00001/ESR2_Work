using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CancelCashCarryHeadCloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "postkey",
                table: "cash_carryhead");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "postkey",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }
    }
}
