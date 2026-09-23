using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class Createsapuserid2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sap_userid",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    bname = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "User Name in User Master Record"),
                    accnt = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "HR Employee ID"),
                    name_text = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true, comment: "Full Name"),
                    department = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "Department"),
                    uflag = table.Column<int>(type: "integer", nullable: true, comment: "User Lock Status"),
                    functiongroup = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Function Group"),
                    subusercategory = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Sub User Category"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sap_userid", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sap_userid");
        }
    }
}
