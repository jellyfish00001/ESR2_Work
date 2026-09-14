using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CreateApprovalFlowTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "approval_flow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    Stepname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Cemplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    ApproverName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Deptid = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    NextFlowId = table.Column<Guid>(type: "uuid", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_approval_flow", x => x.Id);
                },
                comment: "簽核流程主檔");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "approval_flow");
        }
    }
}
