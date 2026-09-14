using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class createvcf_code2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vcf_code",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    timestamp = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "RFC整合時間戳記"),
                    operation_mode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "操作模式"),
                    client = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "客戶端"),
                    account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "供應商或債權人帳戶號碼"),
                    telephone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "第一電話號碼"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "通訊連結備註"),
                    fax_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "傳真號碼"),
                    vat_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "增值稅登記號碼"),
                    account_group = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "供應商帳戶組"),
                    central_deletion_flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "主記錄中央刪除標誌"),
                    country_key = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "國家代碼"),
                    city = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "城市"),
                    name1 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名稱1"),
                    name2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名稱2"),
                    name3 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名稱3"),
                    name4 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "名稱4"),
                    postal_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "郵遞區號"),
                    house_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "門牌號碼"),
                    street1 = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true, comment: "街道1"),
                    street2 = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true, comment: "街道2"),
                    street3 = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true, comment: "街道3"),
                    street4 = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true, comment: "街道4"),
                    create_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "記錄創建日期"),
                    created_by = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "創建者名稱"),
                    customer_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "客戶號碼"),
                    central_posting_block = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "中央過帳限制"),
                    central_purchasing_block = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "中央採購限制"),
                    confirmed_changes_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "確認變更日期"),
                    confirmed_changes_time = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "最後變更確認時間"),
                    central_deletion_block = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "主記錄中央刪除限制"),
                    search_term1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "搜尋詞1"),
                    search_term2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "搜尋詞2"),
                    company_id = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "交易夥伴公司ID"),
                    email_address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "電子郵件地址"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vcf_code", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vcf_code");
        }
    }
}
