using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.DeleteBook;

public sealed record DeleteBookCommand(Guid UserId, Guid BookId) : IRequest<Result>;
