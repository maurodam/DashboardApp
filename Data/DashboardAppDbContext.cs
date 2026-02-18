using DashboardApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardApp.Data
{
    public class DashboardAppDbContext : DbContext
    {
        public DashboardAppDbContext(DbContextOptions<DashboardAppDbContext> options) : base(options)
        {
        }

        public DbSet<ElementCoordinate> ElementCoordinate { get; set; }
        public DbSet<Elements> Elements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ElementCoordinate>()
                .HasOne(ec => ec.Element)
                .WithMany(e => e.Coordinates)
                .HasForeignKey(ec => ec.ElementId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ElementCoordinate>()
                .HasIndex(ec => ec.ElementId)
                .IsUnique();
        }
    }
}
