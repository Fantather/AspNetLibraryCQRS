using AspNetLibraryCQRS.Domain.Models;

namespace AspNetLibraryCQRS.Application.Interfaces
{
    public interface IBookRepository
    {
        Task<Book?> GetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken);
        void Add(Book book);
        void Remove(Book book);
    }

    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
