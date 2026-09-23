using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBDSenarioCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "category",
                table: "bd_senario",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "分類 reimbursement/ advance/ payroll/ mass");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "category",
                table: "bd_senario");
        }
    }
}
