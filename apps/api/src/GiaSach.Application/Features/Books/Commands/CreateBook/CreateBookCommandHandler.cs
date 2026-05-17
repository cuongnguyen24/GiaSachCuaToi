using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Common;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Books;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.CreateBook;

public sealed class CreateBookCommandHandler(
    IBookRepository bookRepository,
    IApplicationDbContext dbContext) : IRequestHandler<CreateBookCommand, Result<BookDetailDto>>
{
    public async Task<Result<BookDetailDto>> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            UserId = request.UserId,
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Description = request.Description?.Trim(),
            Category = request.Category?.Trim(),
            TotalPages = request.TotalPages,
            CurrentPage = request.CurrentPage,
            Status = request.Status,
            StartedAt = DateTimeOffsetNormalizer.ToUtcDate(request.StartedAt),
            FinishedAt = DateTimeOffsetNormalizer.ToUtcDate(request.FinishedAt),
            Rating = request.Rating,
            Thoughts = request.Thoughts?.Trim()
        };

        await bookRepository.AddAsync(book, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(ToDetailDto(book));
    }

    private static BookDetailDto ToDetailDto(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.Description,
        book.Category,
        book.TotalPages,
        book.CurrentPage,
        book.Status,
        book.StartedAt,
        book.FinishedAt,
        book.Rating,
        book.Thoughts,
        book.CoverImageUrl,
        book.ProgressPercent);
}
