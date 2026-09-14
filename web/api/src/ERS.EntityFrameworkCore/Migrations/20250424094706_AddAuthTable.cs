using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddAuthTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auth_menu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    menukey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "菜单key"),
                    menuname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "菜单名称"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_menu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auth_role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rolekey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色key"),
                    rolename = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色名称"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auth_role_api",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rolekey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色key"),
                    apikey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "apikey"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_role_api", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auth_role_menu",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rolekey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色key"),
                    menukey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "菜单key"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_role_menu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auth_user_company",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    userkey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "用户key"),
                    module = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "适用模块,application申请单,finance财务权限用"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_user_company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auth_user_role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    userkey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "用户key"),
                    rolekey = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "角色key"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auth_user_role", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auth_menu");

            migrationBuilder.DropTable(
                name: "auth_role");

            migrationBuilder.DropTable(
                name: "auth_role_api");

            migrationBuilder.DropTable(
                name: "auth_role_menu");

            migrationBuilder.DropTable(
                name: "auth_user_company");

            migrationBuilder.DropTable(
                name: "auth_user_role");
        }
    }
}
