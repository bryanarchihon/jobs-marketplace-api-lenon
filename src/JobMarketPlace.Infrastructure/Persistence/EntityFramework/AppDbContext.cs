using JobMarketPlace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobMarketPlace.Infrastructure.Persistence.EntityFramework
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Contractor> Contractors => Set<Contractor>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobOffer> JobOffers => Set<JobOffer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.FirstName).IsRequired().HasMaxLength(200);
                e.Property(c => c.LastName).IsRequired().HasMaxLength(200);
                e.HasIndex(c => c.LastName);
            });

            modelBuilder.Entity<Contractor>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Name).IsRequired().HasMaxLength(300);
                e.Property(c => c.Rating).HasPrecision(3, 2);
                e.HasIndex(c => c.Name);
            });

            modelBuilder.Entity<Job>(e =>
            {
                e.HasKey(j => j.Id);
                e.Property(j => j.Description).IsRequired().HasMaxLength(2000);
                e.Property(j => j.Budget).HasPrecision(18, 2);
                e.HasIndex(j => j.CustomerId);
            });

            modelBuilder.Entity<JobOffer>(e =>
            {
                e.HasKey(o => o.Id);
                e.Property(o => o.Price).HasPrecision(18, 2);
                e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
                e.HasIndex(o => o.JobId);
                e.HasIndex(o => o.ContractorId);
            });
        }
    }
}
