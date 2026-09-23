using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addeformHeadarchivestatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "archivestatus",
                table: "e_form_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "archivestatus归档状态 wishare,N:待归档,Y:已归档");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "archivestatus",
                table: "e_form_head");
        }
    }
}
