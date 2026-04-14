using Microsoft.EntityFrameworkCore;
using AspNetLibraryCQRS.Models;
using AspNetLibraryCQRS.Data.Configurations;

namespace AspNetLibraryCQRS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new BookConfiguration());
        }
    }
}