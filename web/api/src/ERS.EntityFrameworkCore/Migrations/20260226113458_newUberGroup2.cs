using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class newUberGroup2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UberGroup",
                table: "UberGroup");

            migrationBuilder.RenameTable(
                name: "UberGroup",
                newName: "uber_group");

            migrationBuilder.AddPrimaryKey(
                name: "PK_uber_group",
                table: "uber_group",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_uber_group",
                table: "uber_group");

            migrationBuilder.RenameTable(
                name: "uber_group",
                newName: "UberGroup");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UberGroup",
                table: "UberGroup",
                column: "Id");
        }
    }
}
