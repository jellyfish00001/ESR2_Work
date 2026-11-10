using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class FixUberTransactionalDayOrginProgram : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OrginProgram",
                table: "uber_transactional_day",
                newName: "orgin_program");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "orgin_program",
                table: "uber_transactional_day",
                newName: "OrginProgram");
        }
    }
}
