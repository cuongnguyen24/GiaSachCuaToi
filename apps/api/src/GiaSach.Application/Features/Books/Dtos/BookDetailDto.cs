using GiaSach.Domain.Books;

namespace GiaSach.Application.Features.Books.Dtos;

public sealed record BookDetailDto(
    Guid Id,
    string Title,
    string Author,
    string? Description,
    string? Category,
    int TotalPages,
    int CurrentPage,
    BookStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    int? Rating,
    string? Thoughts,
    string? CoverImageUrl,
    int ProgressPercent);
