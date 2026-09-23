using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0617 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_senario");

            migrationBuilder.CreateTable(
                name: "bd_expense",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    expense_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "費用類別代碼"),
                    expense_name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "費用類別名稱"),
                    expense_name_zhcn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用類別名稱(簡中)"),
                    expense_name_zhtw = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用類別名稱(繁中)"),
                    expense_name_vn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用類別名稱(越文)"),
                    expense_name_es = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用類別名稱(西文)"),
                    expense_name_cz = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "費用類別名稱(捷克文)"),
                    expense_description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "費用類別說明"),
                    account_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "會計科目"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_expense", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bd_expense_senario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    companycategory = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "公司別"),
                    senarioname = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "報銷情景名稱"),
                    keyword = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "關鍵字"),
                    expensecode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "費用類別代碼"),
                    accountcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "會計科目"),
                    auditlevelcode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "核決權限代碼"),
                    descriptionnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "摘要提示"),
                    attachmentnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "上傳附件提示"),
                    attachmentname = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "上傳附件名稱"),
                    requirespaperattachment = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需繳交紙本附件"),
                    requiresinvoice = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需附上發票憑證"),
                    isvatdeductable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可抵扣稅金"),
                    canbypassfinanceapproval = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可跳過會計簽核"),
                    extraformcode = table.Column<int>(type: "integer", nullable: false, comment: "報銷模塊"),
                    assignment = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Assignment"),
                    costcenter = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Cost center"),
                    projectcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Project code"),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "分類 reimbursement/ advance/ payroll/ mass"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_expense_senario", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "bd_expense_idx_expense_code",
                table: "bd_expense",
                column: "expense_code");

            migrationBuilder.CreateIndex(
                name: "bd_expense_idx_expense_name",
                table: "bd_expense",
                column: "expense_name");

            migrationBuilder.CreateIndex(
                name: "bd_expense_senario_idx_expensecode",
                table: "bd_expense_senario",
                column: "expensecode");

            migrationBuilder.CreateIndex(
                name: "bd_expense_senario_idx_senarioname",
                table: "bd_expense_senario",
                column: "senarioname");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_expense");

            migrationBuilder.DropTable(
                name: "bd_expense_senario");

            migrationBuilder.CreateTable(
                name: "bd_senario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    accountcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "會計科目"),
                    assignment = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Assignment"),
                    attachmentnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "附件提示"),
                    auditlevelcode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "核決權限代碼"),
                    canbypassfinanceapproval = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可跳過會計簽核"),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "分類 reimbursement/ advance/ payroll/ mass"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    companycategory = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "公司別"),
                    costcenter = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Cost center"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    descriptionnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "摘要提示"),
                    expensecode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "費用類別代碼"),
                    extraformcode = table.Column<int>(type: "integer", nullable: false, comment: "報銷模塊"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    isvatdeductable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可抵扣稅金"),
                    keyword = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "關鍵字"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    projectcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Project code"),
                    requiresinvoice = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需附上發票憑證"),
                    requirespaperattatchment = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需繳交紙本附件"),
                    senarioname = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "報銷情景名稱")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_senario", x => x.Id);
                });
        }
    }
}
