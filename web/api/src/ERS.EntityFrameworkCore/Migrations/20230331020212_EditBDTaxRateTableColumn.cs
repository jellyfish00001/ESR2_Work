using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class EditBDTaxRateTableColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "bd_taxrate",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sapcode",
                table: "bd_taxrate",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "taxrate",
                table: "bd_taxrate",
                type: "numeric(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "description",
                table: "bd_taxrate");

            migrationBuilder.DropColumn(
                name: "sapcode",
                table: "bd_taxrate");

            migrationBuilder.DropColumn(
                name: "taxrate",
                table: "bd_taxrate");
        }
    }
}
