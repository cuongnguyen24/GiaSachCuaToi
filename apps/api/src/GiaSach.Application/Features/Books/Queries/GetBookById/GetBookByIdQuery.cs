using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Queries.GetBookById;

public sealed record GetBookByIdQuery(Guid UserId, Guid BookId) : IRequest<Result<BookDetailDto>>;
