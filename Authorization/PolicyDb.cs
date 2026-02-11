using Microsoft.EntityFrameworkCore;
using Northwind.Authorization;

namespace [Application Name].UserAuthorization
{
    public class PolicyDb : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = WebApplication.CreateBuilder();
            base.OnConfiguring(optionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString("PolicyDb")));
        }

        public DbSet<Policies> policies { get; set; }
        public DbSet<Claims> claims { get; set; }
        public DbSet<Crs_Policies_Claims> crs_policies_claims { get; set; } 

    }
}
