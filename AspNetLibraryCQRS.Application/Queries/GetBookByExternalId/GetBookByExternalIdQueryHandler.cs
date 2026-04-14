using AspNetLibraryCQRS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetLibraryCQRS.Application.Queries.GetBookByExternalId
{
    public class GetBookByExternalIdQueryHandler(
        IApplicationDbContext dbContext) : IRequestHandler<GetBookByExternalIdQuery, BookDetailsDto?>
    {
        public async Task<BookDetailsDto?> Handle(GetBookByExternalIdQuery request, CancellationToken cancellationToken)
        {
            var book = await dbContext.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.ExternalId == request.ExternalId, cancellationToken);

            if (book == null)
            {
                return null;
            }

            return new BookDetailsDto(
                book.ExternalId,
                book.Title,
                book.Author,
                book.PublishYear,
                book.IsLocked
            );
        }
    }
}
