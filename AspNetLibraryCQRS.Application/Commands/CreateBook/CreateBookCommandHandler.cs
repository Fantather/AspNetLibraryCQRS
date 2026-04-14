using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Domain.Models;
using MediatR;

namespace AspNetLibraryCQRS.Application.Commands.CreateBook
{
    public class CreateBookCommandHandler(
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateBookCommand, int>
    {
        public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var book = Book.Create(request.Title, request.Author, request.PublishYear);
            bookRepository.Add(book);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return book.Id;
        }
    }
}