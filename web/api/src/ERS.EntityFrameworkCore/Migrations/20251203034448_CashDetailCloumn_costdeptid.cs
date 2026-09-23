using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailCloumn_costdeptid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_detail",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "核決部門",
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "costdeptid",
                table: "cash_detail",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "費用歸屬部門");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "costdeptid",
                table: "cash_detail");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_detail",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "核決部門");
        }
    }
}
