using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Common;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.UpdateBook;

public sealed class UpdateBookCommandHandler(
    IBookRepository bookRepository,
    IApplicationDbContext dbContext) : IRequestHandler<UpdateBookCommand, Result<BookDetailDto>>
{
    public async Task<Result<BookDetailDto>> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<BookDetailDto>(new Error("Books.NotFound", "Book not found."));
        }

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Description = request.Description?.Trim();
        book.Category = request.Category?.Trim();
        book.TotalPages = request.TotalPages;
        book.CurrentPage = request.CurrentPage;
        book.Status = request.Status;
        book.StartedAt = DateTimeOffsetNormalizer.ToUtcDate(request.StartedAt);
        book.FinishedAt = DateTimeOffsetNormalizer.ToUtcDate(request.FinishedAt);
        book.Rating = request.Rating;
        book.Thoughts = request.Thoughts?.Trim();

        if (book.CurrentPage > 0)
        {
            book.LastReadAt = DateTimeOffset.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new BookDetailDto(
            book.Id, book.Title, book.Author, book.Description, book.Category,
            book.TotalPages, book.CurrentPage, book.Status, book.StartedAt, book.FinishedAt,
            book.Rating, book.Thoughts, book.CoverImageUrl, book.ProgressPercent));
    }
}
