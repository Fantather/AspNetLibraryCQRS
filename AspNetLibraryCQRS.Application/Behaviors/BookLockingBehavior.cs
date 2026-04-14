using AspNetLibraryCQRS.Application.Interfaces;
using AspNetLibraryCQRS.Domain.Models;
using MediatR;

namespace AspNetLibraryCQRS.Application.Behaviors
{
    public interface IRequireLocking
    {
        Guid ExternalId { get; }
    }

    public class BookLockingBehavior<TRequest, TResponse>(
        IBookRepository repository,
        IUnitOfWork unitOfWork) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequireLocking
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            Book? book = await repository.GetByExternalIdAsync(request.ExternalId, cancellationToken);

            if (book == null || book.IsLocked)
            {
                return default!;    // Возвращаю значение по умолчанию, это fasle для IRequest<bool>
            }

            book.Lock();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            try
            {
                return await next();
            }
            finally
            {
                // Снимаем блокировку после завершения обработчика
                book.Unlock();
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
