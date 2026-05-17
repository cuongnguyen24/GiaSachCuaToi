using GiaSach.Domain.Reading;

namespace GiaSach.Application.Abstractions.Persistence;

public interface IQuoteRepository
{
    Task AddAsync(Quote quote, CancellationToken cancellationToken = default);
    Task<Quote?> GetByIdAsync(Guid quoteId, Guid bookId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Quote quote, CancellationToken cancellationToken = default);
}
