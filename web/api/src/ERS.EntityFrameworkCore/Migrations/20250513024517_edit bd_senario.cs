using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class editbd_senario : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "projectcode",
                table: "bd_senario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Project code",
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 50,
                oldComment: "Project code");

            migrationBuilder.AlterColumn<string>(
                name: "costcenter",
                table: "bd_senario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Cost center",
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 50,
                oldComment: "Cost center");

            migrationBuilder.AlterColumn<string>(
                name: "assignment",
                table: "bd_senario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Assignment",
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 50,
                oldComment: "Assignment");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "projectcode",
                table: "bd_senario",
                type: "integer",
                maxLength: 50,
                nullable: false,
                defaultValue: 0,
                comment: "Project code",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Project code");

            migrationBuilder.AlterColumn<int>(
                name: "costcenter",
                table: "bd_senario",
                type: "integer",
                maxLength: 50,
                nullable: false,
                defaultValue: 0,
                comment: "Cost center",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Cost center");

            migrationBuilder.AlterColumn<int>(
                name: "assignment",
                table: "bd_senario",
                type: "integer",
                maxLength: 50,
                nullable: false,
                defaultValue: 0,
                comment: "Assignment",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Assignment");
        }
    }
}
