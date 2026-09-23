using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateOcrResultTable0526_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "responsibleparty",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "承擔方");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "responsibleparty",
                table: "bd_invoice_folder");
        }
    }
}
