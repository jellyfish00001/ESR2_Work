using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddOCRResultsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "endstation",
                table: "bd_invoice_folder",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "抵達站");

            migrationBuilder.AddColumn<string>(
                name: "identificationno",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "票據識別碼");

            migrationBuilder.AddColumn<decimal>(
                name: "importtaxamount",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "進口稅");

            migrationBuilder.AddColumn<string>(
                name: "invoicetitle",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "發票標題");

            migrationBuilder.AddColumn<string>(
                name: "ocrid",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "OCR識別記錄表ID");

            migrationBuilder.AddColumn<string>(
                name: "productinfo",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "商品資訊");

            migrationBuilder.AddColumn<decimal>(
                name: "quantity",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "數量");

            migrationBuilder.AddColumn<string>(
                name: "remarks",
                table: "bd_invoice_folder",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "備註");

            migrationBuilder.AddColumn<decimal>(
                name: "servicefee",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "服務費/推廣貿易服務費");

            migrationBuilder.AddColumn<decimal>(
                name: "shippingfee",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "運輸費");

            migrationBuilder.AddColumn<string>(
                name: "source",
                table: "bd_invoice_folder",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "票據來源");

            migrationBuilder.AddColumn<string>(
                name: "startstation",
                table: "bd_invoice_folder",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "出發站");

            migrationBuilder.AddColumn<string>(
                name: "taxbase",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "營業/增值税基");

            migrationBuilder.AddColumn<decimal>(
                name: "transactionfee",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "手續費");

            migrationBuilder.CreateTable(
                name: "ocr_results",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    identification_no = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "存票據上唯一值識別碼"),
                    invoice_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票號碼"),
                    invoice_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票代碼"),
                    invoice_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "發票標題"),
                    invoice_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "發票日期"),
                    invoice_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票類型"),
                    un_tax_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "不含稅金額"),
                    tax_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "營業/增值稅額"),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "發票金額"),
                    currency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "幣別"),
                    buyer_tax_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "購買方稅號"),
                    buyer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "購貨方名稱"),
                    seller_tax_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "銷售方稅號"),
                    seller_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "銷售方名稱"),
                    tax_rate = table.Column<decimal>(type: "numeric", nullable: true, comment: "營業/增值稅率"),
                    tax_base = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "營業/增值税基"),
                    import_tax_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "進口稅"),
                    service_fee = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "服務費/推廣貿易服務費"),
                    shipping_fee = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "運輸費"),
                    transaction_fee = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "手續費"),
                    quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "數量"),
                    product_info = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "商品資訊"),
                    start_station = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "出發站"),
                    end_station = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "抵達站"),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "備註"),
                    sereial_no_a = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "流水號/編碼"),
                    sereial_no_b = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "流水號/編碼"),
                    sereial_no_c = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "流水號/編碼"),
                    amount_a = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "金額"),
                    amount_b = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "金額"),
                    amount_c = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "金額"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ocr_results", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ocr_results_idx_identification_no",
                table: "ocr_results",
                column: "identification_no");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ocr_results");

            migrationBuilder.DropColumn(
                name: "endstation",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "identificationno",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "importtaxamount",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "invoicetitle",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "ocrid",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "productinfo",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "quantity",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "remarks",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "servicefee",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "shippingfee",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "source",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "startstation",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "taxbase",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "transactionfee",
                table: "bd_invoice_folder");
        }
    }
}
