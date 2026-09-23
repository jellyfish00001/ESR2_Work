﻿using ERS.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERS.Filter
{
    public class ERSLogDbContext : DbContext
    {
        public DbSet<ErrorLog> ErrorLog { get; set; }

        public ERSLogDbContext(DbContextOptions<ERSLogDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // 如有特殊字段约束可在此配置
        }
    }
}
