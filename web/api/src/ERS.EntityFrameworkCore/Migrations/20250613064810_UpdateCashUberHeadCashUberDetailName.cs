using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateCashUberHeadCashUberDetailName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_form_uber_head",
                table: "cash_form_uber_head");

            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_form_uber_detail",
                table: "cash_form_uber_detail");

            migrationBuilder.RenameTable(
                name: "cash_form_uber_head",
                newName: "cash_uber_head");

            migrationBuilder.RenameTable(
                name: "cash_form_uber_detail",
                newName: "cash_uber_detail");

            migrationBuilder.RenameIndex(
                name: "cash_form_uber_head_pk",
                table: "cash_uber_head",
                newName: "cash_uber_head_pk");

            migrationBuilder.RenameIndex(
                name: "cash_form_uber_detail_pk",
                table: "cash_uber_detail",
                newName: "cash_uber_detail_pk");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_uber_head",
                table: "cash_uber_head",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail",
                column: "item");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_uber_head",
                table: "cash_uber_head");

            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail");

            migrationBuilder.RenameTable(
                name: "cash_uber_head",
                newName: "cash_form_uber_head");

            migrationBuilder.RenameTable(
                name: "cash_uber_detail",
                newName: "cash_form_uber_detail");

            migrationBuilder.RenameIndex(
                name: "cash_uber_head_pk",
                table: "cash_form_uber_head",
                newName: "cash_form_uber_head_pk");

            migrationBuilder.RenameIndex(
                name: "cash_uber_detail_pk",
                table: "cash_form_uber_detail",
                newName: "cash_form_uber_detail_pk");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_form_uber_head",
                table: "cash_form_uber_head",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_form_uber_detail",
                table: "cash_form_uber_detail",
                column: "item");
        }
    }
}
