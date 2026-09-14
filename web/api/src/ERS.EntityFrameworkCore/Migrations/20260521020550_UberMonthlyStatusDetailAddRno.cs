using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UberMonthlyStatusDetailAddRno : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "rno",
                table: "uber_monthly_status_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "單號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rno",
                table: "uber_monthly_status_detail");
        }
    }
}
