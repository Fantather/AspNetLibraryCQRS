using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AspNetLibraryCQRS.Domain.Models;

namespace AspNetLibraryCQRS.Infrastructure.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);

            builder.HasIndex(b => b.ExternalId)
                .IsUnique();

            builder.Property(b => b.Title)
                .HasMaxLength(250);

            builder.Property(b => b.Author)
                .HasMaxLength(150);

            builder.ToTable("Books", b => b.IsTemporal(
                t =>
                {
                    t.UseHistoryTable("BookHistory");
                    t.HasPeriodStart("ValidFrom");
                    t.HasPeriodEnd("ValidTo");
                }));
        }
    }
}