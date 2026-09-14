using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class removecash_carrydetailpost_status : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "post_status",
                table: "cash_carrydetail");

            migrationBuilder.AddColumn<Guid>(
                name: "cashcarryheadid",
                table: "cash_carrydetail",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "傳票 Header ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cashcarryheadid",
                table: "cash_carrydetail");

            migrationBuilder.AddColumn<string>(
                name: "post_status",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Posted: 已入帳 Reversed: 已迴轉 Unposted: 未入帳");
        }
    }
}
