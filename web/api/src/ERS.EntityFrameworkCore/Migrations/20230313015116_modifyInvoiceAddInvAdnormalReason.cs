using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyInvoiceAddInvAdnormalReason : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "invabnormalreason",
                table: "invoice",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "发票异常原因");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invabnormalreason",
                table: "invoice");
        }
    }
}
