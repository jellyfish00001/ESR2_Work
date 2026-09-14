using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddDeptidtoSignLevel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "deptid",
                table: "bd_signlevel",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "部門代碼");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deptid",
                table: "bd_signlevel");
        }
    }
}
