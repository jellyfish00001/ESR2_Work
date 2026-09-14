using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCarryDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "historyUpdate",
                table: "cash_carrydetail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "更改紀錄 ['OLD'/'NEW' '更改過欄位']");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "historyUpdate",
                table: "cash_carrydetail");
        }
    }
}
