using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddDfcostcenter : Migration
    {
        /// <summary>
        /// df_costcenter 資料表本身就存在於資料庫中，並沒有透過 EF Core 建立。
        /// 入賬明細中的 CostCenter 需經過此表查詢，當前只用做查詢並不更動資料庫型別。
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "df_costcenter",
            //    columns: table => new
            //    {
            //        kostl = table.Column<string>(type: "text", nullable: true),
            //        datbi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        datab = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        bukrs = table.Column<string>(type: "text", nullable: true),
            //        ktext_cc = table.Column<string>(type: "text", nullable: true),
            //        ltext_cc = table.Column<string>(type: "text", nullable: true),
            //        batch_id = table.Column<string>(type: "text", nullable: true),
            //        version_id = table.Column<int>(type: "integer", nullable: true),
            //        updt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //    });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "df_costcenter");
        }
    }
}

