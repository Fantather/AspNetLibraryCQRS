using AspNetLibraryCQRS.Application.Commands.CreateBook;
using AspNetLibraryCQRS.Application.Commands.DeleteBook;
using AspNetLibraryCQRS.Application.Commands.UpdateBook;
using AspNetLibraryCQRS.Application.Queries.GetBookByExternalId;
using AspNetLibraryCQRS.Application.Queries.GetBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AspNetLibraryCQRS.Controllers
{
    public class BooksController(ISender sender) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] string? authorFilter, CancellationToken cancellationToken)
        {
            GetBooksQuery query = new(authorFilter);
            List<BookDto> books = await sender.Send(query, cancellationToken);
            return View(books);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateBookCommand command, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(command);
            }

            await sender.Send(command, cancellationToken);

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetBookByExternalIdQuery(id);
            var book = await sender.Send(query, cancellationToken);

            if (book == null)
                return NotFound();

            var command = new UpdateBookCommand(
                book.ExternalId,
                book.Title,
                book.Author,
                book.PublishYear
            );

            return View(command);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateBookCommand command, CancellationToken cancellationToken)
        {
            if (id != command.ExternalId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(command);
            }

            bool result = await sender.Send(command, cancellationToken);
            if (!result)
            {
                // Если сработала блокировка, показываем ошибку прямо на странице формы
                ModelState.AddModelError("", "Книга не найдена или в данный момент редактируется другим пользователем");
                return View(command);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteBookCommand(id);
            var result = await sender.Send(command, cancellationToken);

            if (!result)
            {
                TempData["ErrorMessage"] = "Не удалось удалить книгу: она заблокирована";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
