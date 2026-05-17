using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.CreateQuote;

public sealed record CreateQuoteCommand(Guid UserId, Guid BookId, int? Page, string Content)
    : IRequest<Result<QuoteDto>>;
