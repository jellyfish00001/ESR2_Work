using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class EmpOrgLvAddtree_level_nameAndsupv_lvl_id : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "supv_lvl_id",
                table: "emp_org_lv",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "tree_level_name",
                table: "emp_org_lv",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "supv_lvl_id",
                table: "emp_org_lv");

            migrationBuilder.DropColumn(
                name: "tree_level_name",
                table: "emp_org_lv");
        }
    }
}
