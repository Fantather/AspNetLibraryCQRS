using MediatR;

namespace AspNetLibraryCQRS.Application.Commands.DeleteBook
{
    public record class DeleteBookCommand(
        Guid ExternalId) : IRequest<bool>
    {
    }
}
