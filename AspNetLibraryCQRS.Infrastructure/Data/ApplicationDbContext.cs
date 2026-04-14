using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Domain.Models;
using AspNetLibraryCQRS.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AspNetLibraryCQRS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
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