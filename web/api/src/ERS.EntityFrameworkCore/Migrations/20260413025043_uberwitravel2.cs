using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class uberwitravel2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uber_witravel_signlist",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    trip_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Trip/Eats ID"),
                    status_code = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    status_name = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: true),
                    uber_form_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    expense_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    uber_form_apply_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    reject_reason = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: true),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uber_witravel_signlist", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "uber_witravel_signlist");
        }
    }
}
