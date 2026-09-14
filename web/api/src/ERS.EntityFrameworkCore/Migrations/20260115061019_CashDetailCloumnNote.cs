using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailCloumnNote : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "KR：carryhead下seq的排序, SA: rno下面所有sa排序",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "序號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "序號",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "KR：carryhead下seq的排序, SA: rno下面所有sa排序");
        }
    }
}
