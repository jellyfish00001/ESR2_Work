using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class NewTabelUberMonth : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uber_monthly_status",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    fileRno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "檔案編號"),
                    fileName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "檔案名稱"),
                    monthly = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "月結月份"),
                    path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "minio 路徑"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "比對狀態"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uber_monthly_status", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "uber_monthly_status_detail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    fileRno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "檔案編號"),
                    status = table.Column<bool>(type: "boolean", maxLength: 20, nullable: true, comment: "狀態 True: 符合 False: 不符合"),
                    day_tripid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Uber 日結 tripid"),
                    month_tripid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Uber 月結 tripid"),
                    Day_TransactionAmountInHomeCurrency = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "日結 交易金額（本位幣）"),
                    Month_TransactionAmountInHomeCurrency = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "月結 交易金額（本位幣）"),
                    signStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "簽核狀態"),
                    DropOffDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "下車日期"),
                    email = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "乘客Email"),
                    program = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "方案"),
                    expenseCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用歸屬部門"),
                    islist = table.Column<bool>(type: "boolean", nullable: true, comment: "是否在列表中"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uber_monthly_status_detail", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "uber_monthly_status");

            migrationBuilder.DropTable(
                name: "uber_monthly_status_detail");
        }
    }
}
