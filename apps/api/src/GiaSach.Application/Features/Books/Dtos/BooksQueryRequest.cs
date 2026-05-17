using GiaSach.Domain.Books;

namespace GiaSach.Application.Features.Books.Dtos;

public sealed record BooksQueryRequest(
    string? Search,
    BookStatus? Status,
    string? Category,
    string? SortBy,
    bool Descending,
    int Page,
    int PageSize);
