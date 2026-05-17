using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Books.Dtos;
using MediatR;

namespace GiaSach.Application.Features.Books.Queries.GetBooks;

public sealed class GetBooksQueryHandler(IBookRepository bookRepository)
    : IRequestHandler<GetBooksQuery, PagedResponse<BookDto>>
{
    public async Task<PagedResponse<BookDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
    {
        var sortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "createdAt" : request.SortBy;

        var (items, totalItems) = await bookRepository.SearchAsync(
            request.UserId,
            request.Search,
            request.Status,
            request.Category,
            sortBy,
            request.Descending,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtoItems = items
            .Select(book => new BookDto(
                book.Id,
                book.Title,
                book.Author,
                book.Category,
                book.CoverImageUrl,
                book.Status,
                book.CurrentPage,
                book.TotalPages,
                book.ProgressPercent,
                book.Rating))
            .ToArray();

        return new PagedResponse<BookDto>(dtoItems, request.Page, request.PageSize, totalItems);
    }
}
