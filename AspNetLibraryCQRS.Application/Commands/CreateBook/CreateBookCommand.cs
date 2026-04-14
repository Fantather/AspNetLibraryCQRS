using MediatR;

namespace AspNetLibraryCQRS.Application.Commands.CreateBook
{
    public class CreateBookCommand : IRequest<int>
    {
        public required string Title { get; set; }
        public required string Author { get; set; }
        public int PublishYear { get; set; }
    }
}