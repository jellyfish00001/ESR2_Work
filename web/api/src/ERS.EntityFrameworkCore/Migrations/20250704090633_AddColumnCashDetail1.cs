using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddColumnCashDetail1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "e_form_paper");

            migrationBuilder.RenameIndex(
                name: "rno_idx5",
                table: "cash_head",
                newName: "rno_idx6");

            migrationBuilder.RenameIndex(
                name: "rno_idx4",
                table: "cash_file",
                newName: "rno_idx5");

            migrationBuilder.RenameIndex(
                name: "rno_idx3",
                table: "cash_detail_pst",
                newName: "rno_idx4");

            migrationBuilder.RenameIndex(
                name: "rno_idx2",
                table: "cash_detail",
                newName: "rno_idx3");

            migrationBuilder.RenameIndex(
                name: "rno_idx1",
                table: "cash_amount",
                newName: "rno_idx2");

            migrationBuilder.RenameIndex(
                name: "rno_idx",
                table: "bd_cash_return",
                newName: "rno_idx1");

            migrationBuilder.AddColumn<Guid>(
                name: "senarioid",
                table: "cash_detail",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "senarioname",
                table: "cash_detail",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "senarioid",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "senarioname",
                table: "cash_detail");

            migrationBuilder.RenameIndex(
                name: "rno_idx6",
                table: "cash_head",
                newName: "rno_idx5");

            migrationBuilder.RenameIndex(
                name: "rno_idx5",
                table: "cash_file",
                newName: "rno_idx4");

            migrationBuilder.RenameIndex(
                name: "rno_idx4",
                table: "cash_detail_pst",
                newName: "rno_idx3");

            migrationBuilder.RenameIndex(
                name: "rno_idx3",
                table: "cash_detail",
                newName: "rno_idx2");

            migrationBuilder.RenameIndex(
                name: "rno_idx2",
                table: "cash_amount",
                newName: "rno_idx1");

            migrationBuilder.RenameIndex(
                name: "rno_idx1",
                table: "bd_cash_return",
                newName: "rno_idx");

            migrationBuilder.CreateIndex(
                name: "rno_idx6",
                table: "e_form_paper",
                column: "rno");
        }
    }
}
