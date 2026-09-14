using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AdjustUber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_month_raw",
                type: "text",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_day_raw",
                type: "text",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Trip/Eats ID");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "country",
                table: "uber_month_raw");

            migrationBuilder.DropColumn(
                name: "country",
                table: "uber_day_raw");

            migrationBuilder.AlterColumn<Guid>(
                name: "trip_id",
                table: "uber_month_raw",
                type: "uuid",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<Guid>(
                name: "trip_id",
                table: "uber_day_raw",
                type: "uuid",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Trip/Eats ID");
        }
    }
}

