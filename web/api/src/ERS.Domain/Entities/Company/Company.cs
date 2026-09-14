using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Company
{
    [Table("company")]
    public class Company : BaseEntity
    {
        [Comment("eff date")]
        [Column("effdt")]
        public DateTime? EffDt { get; set; }

        [StringLength(1)]
        [Comment("eff status")]
        [Column("eff_status")]
        public string EffStatus { get; set; }

        [StringLength(30)]
        [Comment("descr")]
        [Column("descr")]
        public string Descr { get; set; }

        [StringLength(10)]
        [Comment("descr short")]
        [Column("descrshort")]
        public string DescrShort { get; set; }

        [StringLength(3)]
        [Comment("country")]
        [Column("country")]
        public string Country { get; set; }

        [StringLength(55)]
        [Comment("address 1")]
        [Column("address1")]
        public string Address1 { get; set; }

        [StringLength(55)]
        [Comment("address 2")]
        [Column("address2")]
        public string Address2 { get; set; }

        [StringLength(55)]
        [Comment("address 3")]
        [Column("address3")]
        public string Address3 { get; set; }

        [StringLength(55)]
        [Comment("address 4")]
        [Column("address4")]
        public string Address4 { get; set; }

        [StringLength(30)]
        [Comment("city")]
        [Column("city")]
        public string City { get; set; }

        [StringLength(4)]
        [Comment("city code address")]
        [Column("city_code_a")]
        public string CityCodeA { get; set; }

        [StringLength(30)]
        [Comment("county")]
        [Column("county")]
        public string County { get; set; }

        [StringLength(6)]
        [Comment("state")]
        [Column("state")]
        public string State { get; set; }

        [StringLength(12)]
        [Comment("post")]
        [Column("postal")]
        public string Postal { get; set; }

        [Comment("資料更新日期")]
        [Column("last_updt_dt")]
        public DateTime? LastUpdtDt { get; set; }

        [StringLength(3)]
        [Comment("language")]
        [Column("language_cd")]
        public string LanguageCd { get; set; }

        [StringLength(7)]
        [Comment("資料來源")]
        [Column("data_source")]
        public string DataSource { get; set; }

        [StringLength(30)]
        [Comment("描述")]
        [Column("descr_ac")]
        public string DescrAc { get; set; }

        [StringLength(4)]
        [Comment("Legal Type")]
        [Column("legal_type")]
        public string LegalType { get; set; }
        
    }
}