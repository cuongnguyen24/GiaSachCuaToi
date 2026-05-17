using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Queries.GetBookById;

public sealed class GetBookByIdQueryHandler(IBookRepository bookRepository)
    : IRequestHandler<GetBookByIdQuery, Result<BookDetailDto>>
{
    public async Task<Result<BookDetailDto>> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<BookDetailDto>(new Error("Books.NotFound", "Book not found."));
        }

        return Result.Success(new BookDetailDto(
            book.Id, book.Title, book.Author, book.Description, book.Category, book.TotalPages,
            book.CurrentPage, book.Status, book.StartedAt, book.FinishedAt, book.Rating,
            book.Thoughts, book.CoverImageUrl, book.ProgressPercent));
    }
}
