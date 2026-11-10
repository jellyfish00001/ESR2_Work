using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_cash_detail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "excelline",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "pstitem",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "stat",
                table: "ar_cash_carrydetail");

            migrationBuilder.AddColumn<string>(
                name: "lieyi",
                table: "ar_cash_carrydetail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "SAP LIEYI");

            migrationBuilder.AddColumn<string>(
                name: "pname",
                table: "ar_cash_carrydetail",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                comment: "SAP PNAME");

            migrationBuilder.AddColumn<string>(
                name: "zlhyd",
                table: "ar_cash_carrydetail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "SAP ZLHYD");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "lieyi",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "pname",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "zlhyd",
                table: "ar_cash_carrydetail");

            migrationBuilder.AddColumn<string>(
                name: "excelline",
                table: "ar_cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Excel行號");

            migrationBuilder.AddColumn<int>(
                name: "pstitem",
                table: "ar_cash_carrydetail",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "過賬項目");

            migrationBuilder.AddColumn<string>(
                name: "stat",
                table: "ar_cash_carrydetail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "狀態");
        }
    }
}
