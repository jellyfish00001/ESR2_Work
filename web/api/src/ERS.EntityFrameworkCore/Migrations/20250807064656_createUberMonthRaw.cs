using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class createUberMonthRaw : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uber_month_raw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    trip_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Trip/Eats ID"),
                    transaction_timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true, comment: "交易時間戳 （UTC）"),
                    request_date_utc = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "预约日期 （UTC）"),
                    request_time_utc = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "预约時間 （UTC）"),
                    request_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "预约日期 （本地）"),
                    request_time = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "预约時間 （本地）"),
                    drop_off_date_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true, comment: "下车日期 （UTC）"),
                    drop_off_time_utc = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "下车時間 （UTC）"),
                    drop_off_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "下车日期 （當地）"),
                    drop_off_time = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "下车時間 （當地）"),
                    request_timezone_offset_from_utc = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "請求與UTC的時區偏移量"),
                    first_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名字"),
                    last_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "姓"),
                    email = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "電子郵件"),
                    employee_id = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true, comment: "員工ID"),
                    service = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "服務"),
                    city = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "城市"),
                    distance = table.Column<decimal>(type: "numeric", nullable: true, comment: "距離 （mi）"),
                    duration = table.Column<long>(type: "bigint", nullable: true, comment: "总時間 （min）"),
                    pickup_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "上车位址"),
                    drop_off_address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "下车位址"),
                    expense_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "費用代碼"),
                    expense_memo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "費用備忘錄"),
                    invoices = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票"),
                    program = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "方案"),
                    group = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false, comment: "群"),
                    payment_method = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "付款方式"),
                    transaction_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "交易類型"),
                    fare_in_local_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以當地貨幣計算的票價（不含稅）"),
                    taxes_in_local_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以當地貨幣表示的稅費"),
                    tip_in_local_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以當地貨幣打賞"),
                    transaction_amount_in_local_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以當地貨幣表示的交易金額（含稅）"),
                    local_currency_code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "本地貨幣代碼"),
                    fare_in_home_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以本國貨幣計算的票價（不含稅）"),
                    taxes_in_home_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "本幣稅費"),
                    tip_in_home_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "本幣中的小費"),
                    transaction_amount_in_home_currency = table.Column<decimal>(type: "numeric", nullable: true, comment: "以本幣表示的交易金額（含稅）"),
                    estimated_service_and_technology_fee = table.Column<decimal>(type: "numeric", nullable: true, comment: "以本國貨幣計算的預計服務費和技術費用（包括稅費，如有）"),
                    file_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "资料来源文件名"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uber_month_raw", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "uber_month_raw");
        }
    }
}
