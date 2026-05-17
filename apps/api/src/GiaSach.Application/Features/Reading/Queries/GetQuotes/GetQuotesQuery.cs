using GiaSach.Application.Features.Reading.Dtos;
using MediatR;

namespace GiaSach.Application.Features.Reading.Queries.GetQuotes;

public sealed record GetQuotesQuery(Guid UserId, Guid BookId) : IRequest<IReadOnlyCollection<QuoteDto>>;
