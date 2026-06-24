using Microsoft.EntityFrameworkCore;
using InvoiceBackend.Models;

namespace InvoiceBackend.Data
{
    public class InvoiceDbContext : DbContext
    {
        // placeholder
        public Guid CurrentTenantId { get; set; }

        public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options) : base(options) {}

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TimeLog> TimeLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TimeLog>().HasKey(t => t.LogId);

            modelBuilder.Entity<User>().HasQueryFilter(u => u.TenantId == CurrentTenantId);
            modelBuilder.Entity<Project>().HasQueryFilter(t => t.TenantId == CurrentTenantId);
            modelBuilder.Entity<TimeLog>().HasQueryFilter(p => p.TenantId == CurrentTenantId);
        }
    }
}