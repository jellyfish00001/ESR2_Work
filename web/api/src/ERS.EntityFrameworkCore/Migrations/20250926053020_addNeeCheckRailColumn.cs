using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addNeeCheckRailColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "idx_corporateregistration_unifiedNo",
                table: "corporate_registration",
                column: "name");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_corporateregistration_unifiedNo",
                table: "corporate_registration");
        }
    }
}
