using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class adjustUberGroup2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "seq",
                table: "uber_emp_group",
                type: "character varying(5)",
                maxLength: 5,
                nullable: true,
                comment: "群組編號(G01,G02...)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq",
                table: "uber_emp_group");
        }
    }
}
