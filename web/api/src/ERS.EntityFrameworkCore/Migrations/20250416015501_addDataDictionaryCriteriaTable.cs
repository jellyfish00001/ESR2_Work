using Microsoft.EntityFrameworkCore.Migrations;
using System;
#nullable disable

namespace ERS.Migrations
{
    public partial class addDataDictionaryCriteriaTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 删除旧的 DataDictionary 表
            migrationBuilder.DropTable(
              name: "data_dictionary");

            // 创建新的 DataDictionary 表
            migrationBuilder.CreateTable(
              name: "data_dictionary",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "類別"),
                value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "值"),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "名稱"),
                name_zhtw = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "名稱(繁中)"),
                name_zhcn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "名稱(簡中)"),
                name_vn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "名稱(越語)"),
                name_es = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "名稱(西語)"),
                name_cz = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "名稱(捷克語)"),
                sort_order = table.Column<int>(type: "int", nullable: false, comment: "排序序號"),
                description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "說明"),
                cdate = table.Column<DateTime>(type: "timestamp", nullable: true),
                mdate = table.Column<DateTime>(type: "timestamp", nullable: true),
                cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                isdeleted = table.Column<bool>(type: "bool", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_data_dictionary", x => x.Id);
            });

            // 删除旧的 DataDictionaryCriteria 表
            migrationBuilder.DropTable(
               name: "data_dictionary_criteria");

            // 创建新的 DataDictionaryCriteria 表
            migrationBuilder.CreateTable(
              name: "data_dictionary_criteria",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                dictionary_id = table.Column<Guid>(type: "uuid", nullable: false),
                criteria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "條件"),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_data_dictionary_criteria", x => x.Id);
            });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            //删除新的 DataDictionary 表
            migrationBuilder.DropTable(
            name: "data_dictionary");

            //删除新的 DataDictionaryCriteria 表
            migrationBuilder.DropTable(
            name: "data_dictionary_criteria");

        }
    }
}
