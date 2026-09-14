using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addcancelreason : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cancelreason",
                table: "cash_head",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Approve Reason");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cancelreason",
                table: "cash_head");
        }
    }
}
