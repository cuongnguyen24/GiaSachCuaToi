using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Books;
using MediatR;

namespace GiaSach.Application.Features.Books.Queries.GetBooks;

public sealed record GetBooksQuery(
    Guid UserId,
    string? Search,
    BookStatus? Status,
    string? Category,
    string? SortBy,
    bool Descending,
    int Page,
    int PageSize) : IRequest<PagedResponse<BookDto>>;
