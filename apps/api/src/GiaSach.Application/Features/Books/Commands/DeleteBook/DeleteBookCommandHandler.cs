using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.DeleteBook;

public sealed class DeleteBookCommandHandler(
    IBookRepository bookRepository,
    IApplicationDbContext dbContext) : IRequestHandler<DeleteBookCommand, Result>
{
    public async Task<Result> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure(new Error("Books.NotFound", "Book not found."));
        }

        await bookRepository.DeleteAsync(book, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
