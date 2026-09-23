using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addbsenaro : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_senario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    companycategory = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "公司別"),
                    senario_name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "報銷情景名稱"),
                    keyword = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "關鍵字"),
                    expensecode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "費用類別代碼"),
                    accountcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "會計科目"),
                    auditlevelcode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "核決權限代碼"),
                    descriptionnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "摘要提示"),
                    attatchmentnotice = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "附件提示"),
                    requirespaperattatchment = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需繳交紙本附件"),
                    requiresinvoice = table.Column<bool>(type: "boolean", nullable: false, comment: "是否需附上發票憑證"),
                    isvatdeductable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可抵扣稅金"),
                    canbypassfinanceapproval = table.Column<bool>(type: "boolean", nullable: false, comment: "是否可跳過會計簽核"),
                    extraformcode = table.Column<int>(type: "integer", nullable: false, comment: "報銷模塊"),
                    assignment = table.Column<int>(type: "integer", maxLength: 50, nullable: false, comment: "Assignment"),
                    costcenter = table.Column<int>(type: "integer", maxLength: 50, nullable: false, comment: "Cost center"),
                    projectcode = table.Column<int>(type: "integer", maxLength: 50, nullable: false, comment: "Project code"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_senario", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_senario");
        }
    }
}
