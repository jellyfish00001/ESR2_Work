using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AdjustUber2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_month_raw",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_day_raw",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Trip/Eats ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_month_raw",
                type: "text",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_day_raw",
                type: "text",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "Trip/Eats ID");
        }
    }
}
