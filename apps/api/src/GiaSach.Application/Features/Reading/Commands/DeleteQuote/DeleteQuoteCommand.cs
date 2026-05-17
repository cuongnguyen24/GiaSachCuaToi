using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.DeleteQuote;

public sealed record DeleteQuoteCommand(Guid UserId, Guid BookId, Guid QuoteId) : IRequest<Result>;
