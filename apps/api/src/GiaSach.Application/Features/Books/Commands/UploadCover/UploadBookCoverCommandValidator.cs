using FluentValidation;

namespace GiaSach.Application.Features.Books.Commands.UploadCover;

public sealed class UploadBookCoverCommandValidator : AbstractValidator<UploadBookCoverCommand>
{
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/jpg", "image/png", "image/webp", "image/jfif", "image/pjpeg"];

    public UploadBookCoverCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ContentType).Must(type => AllowedContentTypes.Contains(type))
            .WithMessage("Unsupported image type. Allowed types: jpeg, png, webp.");
    }
}
