using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateEmployeeInfo3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "treeLevelNum",
                table: "employeeinfo",
                newName: "tree_level_num");

            migrationBuilder.RenameColumn(
                name: "treeLevel",
                table: "employeeinfo",
                newName: "tree_level");

            migrationBuilder.RenameColumn(
                name: "terminationDt",
                table: "employeeinfo",
                newName: "termination_dt");

            migrationBuilder.RenameColumn(
                name: "supvLvlId",
                table: "employeeinfo",
                newName: "supv_lvl_id");

            migrationBuilder.RenameColumn(
                name: "supervisorId",
                table: "employeeinfo",
                newName: "supervisor_id");

            migrationBuilder.RenameColumn(
                name: "salLocationA",
                table: "employeeinfo",
                newName: "sal_location_a");

            migrationBuilder.RenameColumn(
                name: "salLocation",
                table: "employeeinfo",
                newName: "sal_location");

            migrationBuilder.RenameColumn(
                name: "phoneA",
                table: "employeeinfo",
                newName: "phone_a");

            migrationBuilder.RenameColumn(
                name: "officerLevelA",
                table: "employeeinfo",
                newName: "officer_level_a");

            migrationBuilder.RenameColumn(
                name: "nameA",
                table: "employeeinfo",
                newName: "name_a");

            migrationBuilder.RenameColumn(
                name: "lastUpdtDt",
                table: "employeeinfo",
                newName: "last_updt_dt");

            migrationBuilder.RenameColumn(
                name: "lastHireDt",
                table: "employeeinfo",
                newName: "last_hire_dt");

            migrationBuilder.RenameColumn(
                name: "laborType",
                table: "employeeinfo",
                newName: "labor_type");

            migrationBuilder.RenameColumn(
                name: "jobtitleDescr",
                table: "employeeinfo",
                newName: "jobtitle_descr");

            migrationBuilder.RenameColumn(
                name: "jobFamily",
                table: "employeeinfo",
                newName: "job_family");

            migrationBuilder.RenameColumn(
                name: "hireDt",
                table: "employeeinfo",
                newName: "hire_dt");

            migrationBuilder.RenameColumn(
                name: "emailAddressA",
                table: "employeeinfo",
                newName: "email_address_a");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "tree_level_num",
                table: "employeeinfo",
                newName: "treeLevelNum");

            migrationBuilder.RenameColumn(
                name: "tree_level",
                table: "employeeinfo",
                newName: "treeLevel");

            migrationBuilder.RenameColumn(
                name: "termination_dt",
                table: "employeeinfo",
                newName: "terminationDt");

            migrationBuilder.RenameColumn(
                name: "supv_lvl_id",
                table: "employeeinfo",
                newName: "supvLvlId");

            migrationBuilder.RenameColumn(
                name: "supervisor_id",
                table: "employeeinfo",
                newName: "supervisorId");

            migrationBuilder.RenameColumn(
                name: "sal_location_a",
                table: "employeeinfo",
                newName: "salLocationA");

            migrationBuilder.RenameColumn(
                name: "sal_location",
                table: "employeeinfo",
                newName: "salLocation");

            migrationBuilder.RenameColumn(
                name: "phone_a",
                table: "employeeinfo",
                newName: "phoneA");

            migrationBuilder.RenameColumn(
                name: "officer_level_a",
                table: "employeeinfo",
                newName: "officerLevelA");

            migrationBuilder.RenameColumn(
                name: "name_a",
                table: "employeeinfo",
                newName: "nameA");

            migrationBuilder.RenameColumn(
                name: "last_updt_dt",
                table: "employeeinfo",
                newName: "lastUpdtDt");

            migrationBuilder.RenameColumn(
                name: "last_hire_dt",
                table: "employeeinfo",
                newName: "lastHireDt");

            migrationBuilder.RenameColumn(
                name: "labor_type",
                table: "employeeinfo",
                newName: "laborType");

            migrationBuilder.RenameColumn(
                name: "jobtitle_descr",
                table: "employeeinfo",
                newName: "jobtitleDescr");

            migrationBuilder.RenameColumn(
                name: "job_family",
                table: "employeeinfo",
                newName: "jobFamily");

            migrationBuilder.RenameColumn(
                name: "hire_dt",
                table: "employeeinfo",
                newName: "hireDt");

            migrationBuilder.RenameColumn(
                name: "email_address_a",
                table: "employeeinfo",
                newName: "emailAddressA");
        }
    }
}
