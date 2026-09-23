using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addBDInvoiceRail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_invoice_rail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoicerail = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sn = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    taxrate = table.Column<decimal>(type: "decimal", nullable: false),
                    year = table.Column<decimal>(type: "decimal", nullable: false),
                    month = table.Column<decimal>(type: "decimal", nullable: false),
                    initno = table.Column<decimal>(type: "decimal", nullable: false),
                    item = table.Column<decimal>(type: "decimal", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_invoice_rail", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_invoice_rail");
        }
    }
}
