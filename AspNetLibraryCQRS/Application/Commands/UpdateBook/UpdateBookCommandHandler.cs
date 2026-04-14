using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Data;
using AspNetLibraryCQRS.Models;
using MediatR;
namespace AspNetLibraryCQRS.Application.Commands.UpdateBook
{
    public class UpdateBookCommandHandler(
    IBookRepository repository,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateBookCommand, bool>
    {
        public async Task<bool> Handle(UpdateBookCommand command, CancellationToken cancellationToken)
        {
            Book? book = await repository.GetByExternalIdAsync(command.ExternalId, cancellationToken);
            book.UpdateDetails(command.Title, command.Author, command.PublishYear);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
