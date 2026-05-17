using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.UploadCover;

public sealed record UploadBookCoverCommand(
    Guid UserId,
    Guid BookId,
    Stream FileStream,
    string FileName,
    string ContentType) : IRequest<Result<BookCoverUploadResultDto>>;
