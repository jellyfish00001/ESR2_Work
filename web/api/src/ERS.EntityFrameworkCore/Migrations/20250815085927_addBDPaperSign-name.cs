using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addBDPaperSignname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "關聯cash_detail seq",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "unknown");

            migrationBuilder.AddColumn<string>(
                name: "emplid_name",
                table: "bd_paper_sign",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "emplid_name",
                table: "bd_paper_sign");

            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "unknown",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "關聯cash_detail seq");
        }
    }
}
