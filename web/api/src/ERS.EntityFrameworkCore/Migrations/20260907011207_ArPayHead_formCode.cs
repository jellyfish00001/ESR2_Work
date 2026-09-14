using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArPayHead_formCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "form_type",
                table: "ar_payment_head",
                newName: "formcode");

            migrationBuilder.AlterColumn<decimal>(
                name: "tax_amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "分攤稅金",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "分攤稅金");

            migrationBuilder.AlterColumn<decimal>(
                name: "net_amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "分攤淨額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "分攤金額（未稅）");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: false,
                comment: "分攤總金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "分攤金額（含稅）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "formcode",
                table: "ar_payment_head",
                newName: "form_type");

            migrationBuilder.AlterColumn<decimal>(
                name: "tax_amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: true,
                comment: "分攤稅金",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "分攤稅金");

            migrationBuilder.AlterColumn<decimal>(
                name: "net_amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: true,
                comment: "分攤金額（未稅）",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "分攤淨額");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_payment_project",
                type: "numeric(15,2)",
                nullable: false,
                comment: "分攤金額（含稅）",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "分攤總金額");
        }
    }
}
