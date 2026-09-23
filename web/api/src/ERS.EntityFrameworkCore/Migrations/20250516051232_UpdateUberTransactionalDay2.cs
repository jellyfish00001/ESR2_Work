using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateUberTransactionalDay2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "pickup_address",
                table: "uber_transactional_day",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "上车位址",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "上车位址");

            migrationBuilder.AlterColumn<string>(
                name: "expense_memo",
                table: "uber_transactional_day",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "費用備忘錄",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "費用備忘錄");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_address",
                table: "uber_transactional_day",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "下车位址",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "下车位址");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "pickup_address",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "上车位址",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "上车位址");

            migrationBuilder.AlterColumn<string>(
                name: "expense_memo",
                table: "uber_transactional_day",
                type: "text",
                nullable: true,
                comment: "費用備忘錄",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "費用備忘錄");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_address",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "下车位址",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "下车位址");
        }
    }
}
