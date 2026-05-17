using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using GiaSach.Domain.Reading;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.CreateNote;

public sealed class CreateNoteCommandHandler(
    IBookRepository bookRepository,
    INoteRepository noteRepository,
    IApplicationDbContext dbContext) : IRequestHandler<CreateNoteCommand, Result<NoteDto>>
{
    public async Task<Result<NoteDto>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<NoteDto>(new Error("Reading.BookNotFound", "Book not found."));
        }

        var note = new Note
        {
            BookId = request.BookId,
            Page = request.Page,
            Content = request.Content.Trim()
        };

        await noteRepository.AddAsync(note, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new NoteDto(note.Id, note.BookId, note.Page, note.Content, note.CreatedAt, note.UpdatedAt));
    }
}
