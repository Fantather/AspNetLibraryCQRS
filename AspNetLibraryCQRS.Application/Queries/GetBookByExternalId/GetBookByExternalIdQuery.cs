using MediatR;

namespace AspNetLibraryCQRS.Application.Queries.GetBookByExternalId
{
    public record GetBookByExternalIdQuery(Guid ExternalId) : IRequest<BookDetailsDto?>;
}
