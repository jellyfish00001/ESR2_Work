using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class bd_taxrate_cloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "taxtype",
                table: "bd_taxrate",
                type: "text",
                nullable: true,
                comment: "普票N / 專票F 使用稅別差異");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "taxtype",
                table: "bd_taxrate");
        }
    }
}
