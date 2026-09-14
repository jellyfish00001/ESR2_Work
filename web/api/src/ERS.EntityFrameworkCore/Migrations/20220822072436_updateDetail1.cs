using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateDetail1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "isaccordnumber",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "是否符合我方人數規範 Y/N",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "是否符合我方人數規範 Y/N");

            migrationBuilder.AlterColumn<string>(
                name: "isaccordcost",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "是否符合費用規範 Y/N",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "是否符合費用規範 Y/N");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "isaccordnumber",
                table: "cash_detail",
                type: "text",
                nullable: true,
                comment: "是否符合我方人數規範 Y/N",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "是否符合我方人數規範 Y/N");

            migrationBuilder.AlterColumn<string>(
                name: "isaccordcost",
                table: "cash_detail",
                type: "text",
                nullable: true,
                comment: "是否符合費用規範 Y/N",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "是否符合費用規範 Y/N");
        }
    }
}
