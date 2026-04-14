namespace AspNetLibraryCQRS.Application.Queries.GetBookByExternalId
{
    public record BookDetailsDto(
        Guid ExternalId,
        string Title,
        string Author,
        int PublishYear,
        bool IsLocked);
}
