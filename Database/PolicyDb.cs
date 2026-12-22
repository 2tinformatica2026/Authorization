using Microsoft.EntityFrameworkCore;
using Northwind.Authorization;

namespace Authorization.Database
{
    public class PolicyDb : DbContext
    {
        private const string configuration_ConnectionString = "PolicyDb";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = WebApplication.CreateBuilder();
            base.OnConfiguring(optionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString(configuration_ConnectionString)));
        }

        public DbSet<Policies> policies { get; set; }
        public DbSet<Claims> claims { get; set; }
        public DbSet<Crs_Policies_Claims> crs_policies_claims { get; set; } 

    }
}
