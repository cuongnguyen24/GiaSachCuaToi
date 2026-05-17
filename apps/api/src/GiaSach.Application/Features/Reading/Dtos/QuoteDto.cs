namespace GiaSach.Application.Features.Reading.Dtos;

public sealed record QuoteDto(
    Guid Id,
    Guid BookId,
    int? Page,
    string Content,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
