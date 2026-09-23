using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddUberTransactionalDayCompany : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "uber_transactional_day",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司别");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company",
                table: "uber_transactional_day");
        }
    }
}
