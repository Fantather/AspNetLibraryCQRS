using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetLibraryCQRS.Infrastructure.Data.Repositories
{
    public class BookRepository(ApplicationDbContext context) : IBookRepository
    {
        public async Task<Book?> GetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken)
        {
            return await context.Books.FirstOrDefaultAsync(b => b.ExternalId == externalId, cancellationToken);
        }

        public void Add(Book book) => context.Books.Add(book);

        public void Remove(Book book) => context.Books.Remove(book);
    }

    public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return context.SaveChangesAsync(cancellationToken);
        }
    }
}
