

using database_connection.Models;
using Microsoft.EntityFrameworkCore;

namespace database_connection.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>() .ToTable("Employee");

            modelBuilder.Entity<Employee>().HasKey(e => e.Id);

            modelBuilder.Entity<Employee>().Property(e => e.Name).HasMaxLength(100).IsUnicode(false);
        }
    }
}
