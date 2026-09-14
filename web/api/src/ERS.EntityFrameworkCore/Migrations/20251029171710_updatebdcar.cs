using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatebdcar : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "bd_car",
                type: "numeric(18,3)",
                nullable: false,
                comment: "补助金额（每公里）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "补助金额（每公里）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "bd_car",
                type: "numeric(18,2)",
                nullable: false,
                comment: "补助金额（每公里）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,3)",
                oldComment: "补助金额（每公里）");
        }
    }
}
