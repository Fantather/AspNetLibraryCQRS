using MediatR;

namespace AspNetLibraryCQRS.Application.Queries.GetBooks
{
    public record GetBooksQuery(string? AuthorFilter) : IRequest<List<BookDto>>;
}
