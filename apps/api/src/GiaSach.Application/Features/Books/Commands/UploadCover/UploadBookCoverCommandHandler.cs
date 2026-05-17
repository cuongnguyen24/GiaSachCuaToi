using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Files;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Books.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Books.Commands.UploadCover;

public sealed class UploadBookCoverCommandHandler(
    IBookRepository bookRepository,
    IFileStorage fileStorage,
    IImageProcessor imageProcessor,
    IApplicationDbContext dbContext) : IRequestHandler<UploadBookCoverCommand, Result<BookCoverUploadResultDto>>
{
    public async Task<Result<BookCoverUploadResultDto>> Handle(UploadBookCoverCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<BookCoverUploadResultDto>(new Error("Books.NotFound", "Book not found."));
        }

        var coverResult = await fileStorage.SaveAsync(request.FileStream, request.FileName, request.ContentType, cancellationToken);

        request.FileStream.Position = 0;
        await using var spineStream = await imageProcessor.CreateBookSpineAsync(request.FileStream, cancellationToken);
        var spineResult = await fileStorage.SaveAsync(spineStream, $"spine-{request.FileName}", "image/png", cancellationToken);

        book.CoverImageUrl = coverResult.PublicUrl;
        book.SpineImageUrl = spineResult.PublicUrl;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new BookCoverUploadResultDto(book.Id, coverResult.PublicUrl, spineResult.PublicUrl));
    }
}
