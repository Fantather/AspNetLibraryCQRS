using Microsoft.EntityFrameworkCore;
using AspNetLibraryCQRS.Domain.Models;

namespace AspNetLibraryCQRS.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Book> Books { get; }
    }
}