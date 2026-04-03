using FinanceDashboardBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboardBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<FinancialRecord> FinancialRecords => Set<FinancialRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Viewer" },
                new Role { Id = 2, Name = "Analyst" },
                new Role { Id = 3, Name = "Admin" }
            );
        }
    }
}