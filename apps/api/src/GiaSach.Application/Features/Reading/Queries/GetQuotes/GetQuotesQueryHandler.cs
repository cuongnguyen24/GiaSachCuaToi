using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Reading.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Application.Features.Reading.Queries.GetQuotes;

public sealed class GetQuotesQueryHandler(
    IBookRepository bookRepository,
    IApplicationDbContext dbContext) : IRequestHandler<GetQuotesQuery, IReadOnlyCollection<QuoteDto>>
{
    public async Task<IReadOnlyCollection<QuoteDto>> Handle(GetQuotesQuery request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Array.Empty<QuoteDto>();
        }

        var items = await dbContext.Quotes
            .Where(x => x.BookId == request.BookId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new QuoteDto(x.Id, x.BookId, x.Page, x.Content, x.CreatedAt, x.UpdatedAt))
            .ToListAsync(cancellationToken);

        return items;
    }
}
