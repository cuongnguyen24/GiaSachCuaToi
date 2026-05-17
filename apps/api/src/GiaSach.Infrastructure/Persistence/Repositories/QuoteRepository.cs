using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Reading;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Infrastructure.Persistence.Repositories;

public sealed class QuoteRepository(ApplicationDbContext dbContext) : IQuoteRepository
{
    public Task AddAsync(Quote quote, CancellationToken cancellationToken = default) =>
        dbContext.Quotes.AddAsync(quote, cancellationToken).AsTask();

    public Task<Quote?> GetByIdAsync(Guid quoteId, Guid bookId, CancellationToken cancellationToken = default) =>
        dbContext.Quotes.FirstOrDefaultAsync(x => x.Id == quoteId && x.BookId == bookId, cancellationToken);

    public Task DeleteAsync(Quote quote, CancellationToken cancellationToken = default)
    {
        dbContext.Quotes.Remove(quote);
        return Task.CompletedTask;
    }
}
