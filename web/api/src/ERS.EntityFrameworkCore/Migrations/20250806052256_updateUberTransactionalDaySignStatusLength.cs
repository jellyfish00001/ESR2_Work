using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateUberTransactionalDaySignStatusLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "sign_status",
                table: "uber_transactional_day",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "签核状态(P,已送单;A,已签核;R,已驳回)",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "签核状态(P,已送单;A,已签核;R,已驳回)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "sign_status",
                table: "uber_transactional_day",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "签核状态(P,已送单;A,已签核;R,已驳回)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "签核状态(P,已送单;A,已签核;R,已驳回)");
        }
    }
}
