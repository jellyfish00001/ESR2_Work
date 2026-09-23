using ERSAPP.API.Models.Entities.Result;
using Microsoft.EntityFrameworkCore;

namespace ERSAPP.API.DTOs
{
	public class AppDbContext : DbContext
	{

		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<ResultString> ResultsString { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<ResultString>().HasNoKey();
			//modelBuilder.Entity<CompanyCode>().ToTable("companycode", "dining").HasKey(c => c.company_code);

			// 如果需要进一步配置该实体，可以在此处进行
			// modelBuilder.Entity<ErsResult>().Property(x => x.PropertyName).HasColumnName("ColumnName");
		}
	}
}
