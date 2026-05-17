using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using GiaSach.Domain.Reading;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.CreateQuote;

public sealed class CreateQuoteCommandHandler(
    IBookRepository bookRepository,
    IQuoteRepository quoteRepository,
    IApplicationDbContext dbContext) : IRequestHandler<CreateQuoteCommand, Result<QuoteDto>>
{
    public async Task<Result<QuoteDto>> Handle(CreateQuoteCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<QuoteDto>(new Error("Reading.BookNotFound", "Book not found."));
        }

        var quote = new Quote
        {
            BookId = request.BookId,
            Page = request.Page,
            Content = request.Content.Trim()
        };

        await quoteRepository.AddAsync(quote, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new QuoteDto(quote.Id, quote.BookId, quote.Page, quote.Content, quote.CreatedAt, quote.UpdatedAt));
    }
}
