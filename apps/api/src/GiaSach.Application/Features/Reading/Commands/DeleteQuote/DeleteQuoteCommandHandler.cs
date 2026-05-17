using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.DeleteQuote;

public sealed class DeleteQuoteCommandHandler(
    IBookRepository bookRepository,
    IQuoteRepository quoteRepository,
    IApplicationDbContext dbContext) : IRequestHandler<DeleteQuoteCommand, Result>
{
    public async Task<Result> Handle(DeleteQuoteCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure(new Error("Reading.BookNotFound", "Book not found."));
        }

        var quote = await quoteRepository.GetByIdAsync(request.QuoteId, request.BookId, cancellationToken);
        if (quote is null)
        {
            return Result.Failure(new Error("Reading.QuoteNotFound", "Quote not found."));
        }

        await quoteRepository.DeleteAsync(quote, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
