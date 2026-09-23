using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class dbVendorCloumn_vendorTax : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trip_id",
                table: "uber_transactional_day",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<int>(
                name: "tree_level_num",
                table: "emp_org_cross",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "bdexp",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "'0':除廠商與總務報銷外都可以見；‘1’：只有廠商與總務報銷可見；‘2’：所有類型都可見",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "'0':除大量報銷外都可以見；‘1’：只有大量報銷可見；‘2’：所有類型都可見");

            migrationBuilder.AddColumn<string>(
                name: "vender_tax",
                table: "bd_vender",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "供应商税号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "vender_tax",
                table: "bd_vender");

            migrationBuilder.AlterColumn<Guid>(
                name: "trip_id",
                table: "uber_transactional_day",
                type: "uuid",
                nullable: true,
                comment: "Trip/Eats ID",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "Trip/Eats ID");

            migrationBuilder.AlterColumn<int>(
                name: "tree_level_num",
                table: "emp_org_cross",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "bdexp",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "'0':除大量報銷外都可以見；‘1’：只有大量報銷可見；‘2’：所有類型都可見",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "'0':除廠商與總務報銷外都可以見；‘1’：只有廠商與總務報銷可見；‘2’：所有類型都可見");
        }
    }
}
