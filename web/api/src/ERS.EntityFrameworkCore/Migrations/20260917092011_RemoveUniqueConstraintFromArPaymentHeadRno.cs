using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class RemoveUniqueConstraintFromArPaymentHeadRno : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ar_payment_head_rno_idx",
                table: "ar_payment_head");

            migrationBuilder.CreateIndex(
                name: "ar_payment_head_rno_idx",
                table: "ar_payment_head",
                column: "rno");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ar_payment_head_rno_idx",
                table: "ar_payment_head");

            migrationBuilder.CreateIndex(
                name: "ar_payment_head_rno_idx",
                table: "ar_payment_head",
                column: "rno",
                unique: true);
        }
    }
}
