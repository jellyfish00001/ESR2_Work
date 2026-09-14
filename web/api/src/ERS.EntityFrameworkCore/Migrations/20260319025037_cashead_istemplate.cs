using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashead_istemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "istemplate",
                table: "cash_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "是否為模板(Y/N)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "istemplate",
                table: "cash_head");
        }
    }
}
