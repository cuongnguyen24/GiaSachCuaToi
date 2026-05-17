using FluentValidation;

namespace GiaSach.Application.Features.Books.Commands.UpdateBook;

public sealed class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Author).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Category).MaximumLength(120);
        RuleFor(x => x.TotalPages).GreaterThan(0);
        RuleFor(x => x.CurrentPage).GreaterThanOrEqualTo(0);
        RuleFor(x => x).Must(x => x.CurrentPage <= x.TotalPages)
            .WithMessage("CurrentPage cannot be greater than TotalPages.");
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).When(x => x.Rating.HasValue);
        RuleFor(x => x.Thoughts).MaximumLength(4000);
    }
}
