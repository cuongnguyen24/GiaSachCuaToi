namespace GiaSach.Application.Features.Books.Dtos;

public sealed record BookCoverUploadResultDto(Guid BookId, string CoverImageUrl, string? SpineImageUrl);
