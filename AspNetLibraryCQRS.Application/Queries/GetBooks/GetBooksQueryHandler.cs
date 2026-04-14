using AspNetLibraryCQRS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetLibraryCQRS.Application.Queries.GetBooks
{
    public class GetBooksQueryHandler(
        IApplicationDbContext dbContext) : IRequestHandler<GetBooksQuery, List<BookDto>>
    {
        public async Task<List<BookDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            var query = dbContext.Books.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.AuthorFilter))
            {
                query = query.Where(b => b.Author.Contains(request.AuthorFilter));
            }

            return await query
                .Select(b => new BookDto(
                    b.ExternalId,
                    b.Title,
                    b.Author,
                    b.PublishYear,
                    b.IsLocked))
                .ToListAsync(cancellationToken);
        }
    }
}
