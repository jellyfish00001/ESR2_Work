using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace azure_ocr_api.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dining");

            migrationBuilder.CreateTable(
                name: "ErsResults",
                schema: "dining",
                columns: table => new
                {
                    rno = table.Column<string>(type: "text", nullable: true),
                    item = table.Column<int>(type: "integer", nullable: true),
                    file_type = table.Column<string>(type: "text", nullable: true),
                    file_name = table.Column<string>(type: "text", nullable: true),
                    customer_tax_id = table.Column<string>(type: "text", nullable: true),
                    invoice_date = table.Column<string>(type: "text", nullable: true),
                    invoice_id = table.Column<string>(type: "text", nullable: true),
                    invoice_total = table.Column<int>(type: "integer", nullable: false),
                    items = table.Column<string>(type: "text", nullable: true),
                    sub_total = table.Column<int>(type: "integer", nullable: false),
                    total_tax = table.Column<int>(type: "integer", nullable: false),
                    vendor_name = table.Column<string>(type: "text", nullable: true),
                    vendor_tax_id = table.Column<string>(type: "text", nullable: true),
                    customer_tax_id_compare_result = table.Column<int>(type: "integer", nullable: false),
                    invoice_date_compare_result = table.Column<int>(type: "integer", nullable: false),
                    invoice_id_compare_result = table.Column<int>(type: "integer", nullable: false),
                    invoice_total_compare_result = table.Column<int>(type: "integer", nullable: false),
                    sub_total_compare_result = table.Column<int>(type: "integer", nullable: false),
                    total_tax_compare_result = table.Column<int>(type: "integer", nullable: false),
                    vendor_tax_id_compare_result = table.Column<int>(type: "integer", nullable: false),
                    total_sub_tax_compare_result = table.Column<int>(type: "integer", nullable: false),
                    total_max_compare_result = table.Column<int>(type: "integer", nullable: false),
                    minio_request_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    minio_response_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ocr_request_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ocr_response_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    compare_complete_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    savetime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ocr_content = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "RequestClientIds",
                schema: "dining",
                columns: table => new
                {
                    ea_id = table.Column<string>(type: "text", nullable: true),
                    system_name = table.Column<string>(type: "text", nullable: true),
                    system_desc = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ResponseClientIds",
                schema: "dining",
                columns: table => new
                {
                    client_id = table.Column<string>(type: "text", nullable: true),
                    ea_id = table.Column<string>(type: "text", nullable: true),
                    system_name = table.Column<string>(type: "text", nullable: true),
                    system_desc = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ErsResults",
                schema: "dining");

            migrationBuilder.DropTable(
                name: "RequestClientIds",
                schema: "dining");

            migrationBuilder.DropTable(
                name: "ResponseClientIds",
                schema: "dining");
        }
    }
}
