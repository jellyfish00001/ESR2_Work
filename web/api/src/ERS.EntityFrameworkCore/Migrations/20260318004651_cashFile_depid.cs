using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashFile_depid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "deptid",
                table: "cash_file",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "核決部門（薪資請款拆分條件）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deptid",
                table: "cash_file");
        }
    }
}
