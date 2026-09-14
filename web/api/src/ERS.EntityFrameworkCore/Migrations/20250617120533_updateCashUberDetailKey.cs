using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashUberDetailKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail");

            migrationBuilder.AlterColumn<string>(
                name: "item",
                table: "cash_uber_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail");

            migrationBuilder.AlterColumn<string>(
                name: "item",
                table: "cash_uber_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_uber_detail",
                table: "cash_uber_detail",
                column: "item");
        }
    }
}
