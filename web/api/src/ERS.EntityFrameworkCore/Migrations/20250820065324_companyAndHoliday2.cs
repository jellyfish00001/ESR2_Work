using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class companyAndHoliday2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "company",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "eff date"),
                    eff_status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "eff status"),
                    descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "descr"),
                    descrshort = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "descr short"),
                    country = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "country"),
                    address1 = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true, comment: "address 1"),
                    address2 = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true, comment: "address 2"),
                    address3 = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true, comment: "address 3"),
                    address4 = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: true, comment: "address 4"),
                    city = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "city"),
                    city_code_a = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "city code address"),
                    county = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "county"),
                    state = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "state"),
                    postal = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "post"),
                    last_updt_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "資料更新日期"),
                    language_cd = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "language"),
                    data_source = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true, comment: "資料來源"),
                    descr_ac = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "描述"),
                    legal_type = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "Legal Type"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "holiday",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    holiday_schedule = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "holiday_schedule"),
                    holiday_schedule_descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "holiday_schedule_descr"),
                    holiday_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "holiday_date"),
                    holiday_descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "holiday_descr"),
                    holiday_type = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "假日類型"),
                    holiday_type_descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "假日類型描述"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_holiday", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "company");

            migrationBuilder.DropTable(
                name: "holiday");
        }
    }
}
