using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addpaperSignName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "aemplid_name",
                table: "approval_paper",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "emplid_name",
                table: "approval_paper",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "aemplid_name",
                table: "approval_paper");

            migrationBuilder.DropColumn(
                name: "emplid_name",
                table: "approval_paper");
        }
    }
}
