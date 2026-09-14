using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addbdmealareatable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_meal_area",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    area = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "地区"),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "城市"),
                    gotype1 = table.Column<int>(type: "integer", nullable: false, comment: "-1：前；1：后"),
                    gotype2 = table.Column<int>(type: "integer", nullable: false, comment: "-1：前；1：后"),
                    gotime1 = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "出发时间"),
                    gotime2 = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "出发时间"),
                    backtype1 = table.Column<int>(type: "integer", nullable: false, comment: "-1：前；1：后"),
                    backtype2 = table.Column<int>(type: "integer", nullable: false, comment: "-1：前；1：后"),
                    backtime1 = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "返回时间"),
                    backtime2 = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "返回时间"),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "补助金额"),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "币别"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_meal_area", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_meal_area");
        }
    }
}
