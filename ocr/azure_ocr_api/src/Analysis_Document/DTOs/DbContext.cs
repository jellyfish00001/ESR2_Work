using Microsoft.EntityFrameworkCore;
using Analysis_Document.Models.DataFormat;
using Analysis_Document.Models.UIPermission;
using Analysis_Document.Models;
using System.Text;

namespace azure_ocr_api.src.Analysis_Document.DTOs
{


    public class AppDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration) : base(options)
        {
            _configuration = configuration;
        }
        public DbSet<ErsResult> ErsResults { get; set; }
        public DbSet<RequestClientId> RequestClientIds { get; set; }
        public DbSet<ResponseClientId> ResponseClientIds { get; set; }
        public DbSet<DBCount> DBCounts { get; set; }
        public DbSet<PagePermissions> PagePermissions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 设置默认 schema (dining)
            modelBuilder.HasDefaultSchema(_configuration["ConnectionStrings:DefaultSchema"]);

            modelBuilder.Entity<ErsResult>().HasNoKey();
            modelBuilder.Entity<RequestClientId>().HasNoKey();
            modelBuilder.Entity<ResponseClientId>().HasNoKey();
            modelBuilder.Entity<DBCount>().HasNoKey();
            modelBuilder.Entity<ModelInfo>().HasNoKey();
            modelBuilder.Entity<InvoiceRequestInfo>().HasNoKey();
            modelBuilder.Entity<TableColumnsInfo>().HasNoKey();
            modelBuilder.Entity<ModelFields>().HasNoKey();
            modelBuilder.Entity<EmployeeInfo>().HasNoKey();
            modelBuilder.Entity<PermissionsType>().HasNoKey();
            modelBuilder.Entity<PageInfo>().HasNoKey();
            modelBuilder.Entity<InternalPermissions>().HasNoKey();
            modelBuilder.Entity<PageAuthority>().HasNoKey();
            modelBuilder.Entity<PageId>().HasNoKey();
            modelBuilder.Entity<PageInfo>().HasNoKey();
            modelBuilder.Entity<ModelFieldsItemArray>().HasNoKey();
            modelBuilder.Entity<ModelFieldsTable>().HasNoKey();
            modelBuilder.Entity<ModelFieldsItemTable>().HasNoKey();
            modelBuilder.Entity<RuleBase>().HasNoKey();
            modelBuilder.Entity<DataFormattingBase>().HasNoKey();
            // PagePermissions is a real entity with a key, so do not call HasNoKey() for it.

        }


        public async Task<List<T>> MyFromSqlRawAsync<T>(string sql, params object[] parameters) where T : class
        {
            sql = "SET search_path TO " + _configuration["ConnectionStrings:DefaultSchema"] + ";" + sql;

            return await Set<T>().FromSqlRaw(sql, parameters).ToListAsync();
        }


        /* public async Task<DBCount> DBCountFromSqlRawAsync(string sql, params object[] parameters)
         {
             return await Set<DBCount>().FromSqlRaw(sql, parameters).FirstOrDefaultAsync()??new DBCount();
         }*/

        public async Task<int> MyExecuteSqlRawAsync(string sql, params object[] parameters)
        {


            sql = "SET search_path TO " + _configuration["ConnectionStrings:DefaultSchema"] + ";" + sql;

            return await Database.ExecuteSqlRawAsync(sql, parameters);

        }
        
        public async Task<int> MyExecuteSqlRawAsync2(StringBuilder sql, params object[] parameters)
        {
            try
            {
                var sqlString = "SET search_path TO " + _configuration["ConnectionStrings:DefaultSchema"] + ";"
                    + sql.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").ToString()
                        .Replace("{", "{{").Replace("}", "}}");
                Console.WriteLine(sqlString);
                return await Database.ExecuteSqlRawAsync(sqlString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing SQL: {ex.Message}");
                throw;
            }

        }

        public List<Dictionary<string, object>> MyExecuteRawSql(string sql, params object[] parameters)
        {
            sql = "SET search_path TO " + _configuration["ConnectionStrings:DefaultSchema"] + ";" + sql;

            using (var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_configuration["ConnectionStrings:DatabaseConnection"]).Options, _configuration))
            {
                using (var connection = context.Database.GetDbConnection())
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;
                        if (parameters.Count() > 0)
                        {
                            foreach (var parameter in parameters)
                            {
                                command.Parameters.Add(parameter);
                            }
                        }
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<Dictionary<string, object>>();
                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                                }
                                results.Add(row);
                            }
                            return results;
                        }
                    }
                }
            }
        }

        public  List<Dictionary<string, object>> MyExecuteRawSql(string sql)
        {
             sql = "SET search_path TO " + _configuration["ConnectionStrings:DefaultSchema"] + ";" + sql;

            using (var context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_configuration["ConnectionStrings:DatabaseConnection"]).Options, _configuration))
            {
                using (var connection = context.Database.GetDbConnection())
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;
                        using (var reader = command.ExecuteReader())
                        {
                            var results = new List<Dictionary<string, object>>();
                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                                }
                                results.Add(row);
                            }
                            return results;
                        }
                    }
                }
            }
        }

    }
}
