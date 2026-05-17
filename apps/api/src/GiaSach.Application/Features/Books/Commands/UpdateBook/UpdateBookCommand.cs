using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Books;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.UpdateBook;

public sealed record UpdateBookCommand(
    Guid UserId,
    Guid BookId,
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
    string? Thoughts) : IRequest<Result<BookDetailDto>>;
