using GiaSach.Domain.Books;

namespace GiaSach.Application.Features.Books.Dtos;

public sealed record BookDto(
    Guid Id,
    string Title,
    string Author,
    string? Category,
    string? CoverImageUrl,
    BookStatus Status,
    int CurrentPage,
    int TotalPages,
    int ProgressPercent,
    int? Rating);
