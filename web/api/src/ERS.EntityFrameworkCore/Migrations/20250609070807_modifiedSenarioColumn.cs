using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifiedSenarioColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "attatchmentnotice",
                table: "bd_senario",
                newName: "attachmentnotice");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "attachmentnotice",
                table: "bd_senario",
                newName: "attatchmentnotice");
        }
    }
}
