using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Domain.Models;
using MediatR;

namespace AspNetLibraryCQRS.Application.Commands.DeleteBook
{
    public class DeleteBookCommandHandler(
        IUnitOfWork unitOfWork,
        IBookRepository bookRepository) : IRequestHandler<DeleteBookCommand, bool>
    {
        public async Task<bool> Handle(DeleteBookCommand command, CancellationToken cancellationToken)
        {
            Book? book = await bookRepository.GetByExternalIdAsync(command.ExternalId, cancellationToken);

            if (book == null || book.IsLocked)
            {
                return false;
            }

            bookRepository.Remove(book);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
