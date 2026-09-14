using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addbdcartable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "stat",
                table: "mailtemple");

            migrationBuilder.AddColumn<DateTime>(
                name: "backtime",
                table: "cash_detail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "回到时间(公出誤餐費)");

            migrationBuilder.AddColumn<int>(
                name: "cartype",
                table: "cash_detail",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "车型 (自駕油費）");

            migrationBuilder.AddColumn<string>(
                name: "city",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "城市(公出誤餐費)");

            migrationBuilder.AddColumn<DateTime>(
                name: "gotime",
                table: "cash_detail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "出发时间(公出誤餐費)");

            migrationBuilder.AddColumn<decimal>(
                name: "journey",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "路程数 (自駕油費）");

            migrationBuilder.AddColumn<string>(
                name: "location",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "起始目的地 (自駕油費）");

            migrationBuilder.AddColumn<int>(
                name: "expcategory",
                table: "bdexp",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "报销填写界面：（1：公出误餐费，2：自驾油费）");

            migrationBuilder.CreateTable(
                name: "bd_car",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "类型名称"),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "补助金额（每公里）"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_car", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_car");

            migrationBuilder.DropColumn(
                name: "backtime",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "cartype",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "city",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "gotime",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "journey",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "location",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "expcategory",
                table: "bdexp");

            migrationBuilder.AddColumn<string>(
                name: "stat",
                table: "mailtemple",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");
        }
    }
}
