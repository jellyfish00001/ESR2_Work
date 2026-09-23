using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyDataDictionaryCriteriaTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "data_dictionary_criteria_idx_criteria",
                table: "data_dictionary_criteria");

            migrationBuilder.CreateIndex(
                name: "data_dictionary_criteria_idx_dictionary_id",
                table: "data_dictionary_criteria",
                column: "dictionary_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "data_dictionary_criteria_idx_dictionary_id",
                table: "data_dictionary_criteria");

            migrationBuilder.CreateIndex(
                name: "data_dictionary_criteria_idx_criteria",
                table: "data_dictionary_criteria",
                column: "criteria");
        }
    }
}
