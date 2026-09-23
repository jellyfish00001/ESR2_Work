using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateCash5DataBase : Migration
    {
        /*
         *  requestrno 已存在 CASH_DETAIL 中 ，但 Model Class 有遺漏
         */
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "expensetype",
                table: "cash_head",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "報銷類型 F01:週轉金報銷 or F02:廠商報銷",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "報銷類型 F01:週轉金報銷 or F02:廠商報銷");

            //migrationBuilder.AddColumn<string>(
            //    name: "requestrno",
            //    table: "cash_detail",
            //    type: "character varying(50)",
            //    maxLength: 50,
            //    nullable: true,
            //    comment: "報單號碼");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "requestrno",
            //    table: "cash_detail");

            migrationBuilder.AlterColumn<string>(
                name: "expensetype",
                table: "cash_head",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "報銷類型 F01:週轉金報銷 or F02:廠商報銷",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "報銷類型 F01:週轉金報銷 or F02:廠商報銷");
        }
    }
}
