using AspNetLibraryCQRS.Application.Behaviors;
using MediatR;

namespace AspNetLibraryCQRS.Application.Commands.UpdateBook
{
    public record class UpdateBookCommand(
        Guid ExternalId,
        string Title,
        string Author,
        int PublishYear) : IRequest<bool>, IRequireLocking;
}
