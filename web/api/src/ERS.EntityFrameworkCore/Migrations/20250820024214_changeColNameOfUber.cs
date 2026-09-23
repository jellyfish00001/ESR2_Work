using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class changeColNameOfUber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "transaction_amount_in_local_currency",
                table: "uber_month_raw",
                newName: "transaction_amt_in_local_curr");

            migrationBuilder.RenameColumn(
                name: "transaction_amount_in_home_currency",
                table: "uber_month_raw",
                newName: "transaction_amt_in_home_curr");

            migrationBuilder.RenameColumn(
                name: "request_timezone_offset_from_utc",
                table: "uber_month_raw",
                newName: "request_tzone_offset_from_utc");

            migrationBuilder.RenameColumn(
                name: "estimated_service_and_technology_fee",
                table: "uber_month_raw",
                newName: "estimated_service_and_tech_fee");

            migrationBuilder.RenameColumn(
                name: "transaction_amount_in_local_currency",
                table: "uber_day_raw",
                newName: "transaction_amt_in_local_curr");

            migrationBuilder.RenameColumn(
                name: "transaction_amount_in_home_currency",
                table: "uber_day_raw",
                newName: "transaction_amt_in_home_curr");

            migrationBuilder.RenameColumn(
                name: "request_timezone_offset_from_utc",
                table: "uber_day_raw",
                newName: "request_tzone_offset_from_utc");

            migrationBuilder.RenameColumn(
                name: "estimated_service_and_technology_fee",
                table: "uber_day_raw",
                newName: "estimated_service_and_tech_fee");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "transaction_amt_in_local_curr",
                table: "uber_month_raw",
                newName: "transaction_amount_in_local_currency");

            migrationBuilder.RenameColumn(
                name: "transaction_amt_in_home_curr",
                table: "uber_month_raw",
                newName: "transaction_amount_in_home_currency");

            migrationBuilder.RenameColumn(
                name: "request_tzone_offset_from_utc",
                table: "uber_month_raw",
                newName: "request_timezone_offset_from_utc");

            migrationBuilder.RenameColumn(
                name: "estimated_service_and_tech_fee",
                table: "uber_month_raw",
                newName: "estimated_service_and_technology_fee");

            migrationBuilder.RenameColumn(
                name: "transaction_amt_in_local_curr",
                table: "uber_day_raw",
                newName: "transaction_amount_in_local_currency");

            migrationBuilder.RenameColumn(
                name: "transaction_amt_in_home_curr",
                table: "uber_day_raw",
                newName: "transaction_amount_in_home_currency");

            migrationBuilder.RenameColumn(
                name: "request_tzone_offset_from_utc",
                table: "uber_day_raw",
                newName: "request_timezone_offset_from_utc");

            migrationBuilder.RenameColumn(
                name: "estimated_service_and_tech_fee",
                table: "uber_day_raw",
                newName: "estimated_service_and_technology_fee");
        }
    }
}
