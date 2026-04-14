namespace AspNetLibraryCQRS.Application.Queries.GetBooks
{
    public record BookDto(
        Guid ExternalId,
        string Title,
        string Author,
        int PublishYear,
        bool IsLocked);
}
