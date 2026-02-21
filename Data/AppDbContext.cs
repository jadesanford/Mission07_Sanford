using Microsoft.EntityFrameworkCore;
using Mission7Assignment.Models;

namespace Mission7Assignment.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map to exact table names in the existing SQLite database
            modelBuilder.Entity<Movie>().ToTable("Movies");
            modelBuilder.Entity<Category>().ToTable("Categories");

            // Explicitly tell EF Core these columns are nullable in the database.
            // This is necessary because one or more rows have NULL in these columns
            // and EF Core must use IsDBNull before calling GetString().
            modelBuilder.Entity<Movie>()
                .Property(m => m.Director)
                .IsRequired(false);

            modelBuilder.Entity<Movie>()
                .Property(m => m.Rating)
                .IsRequired(false);

            modelBuilder.Entity<Movie>()
                .Property(m => m.Title)
                .IsRequired(false);
        }
    }
}