using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Reading.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.UpdateNote;

public sealed class UpdateNoteCommandHandler(
    IBookRepository bookRepository,
    INoteRepository noteRepository,
    IApplicationDbContext dbContext) : IRequestHandler<UpdateNoteCommand, Result<NoteDto>>
{
    public async Task<Result<NoteDto>> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure<NoteDto>(new Error("Reading.BookNotFound", "Book not found."));
        }

        var note = await noteRepository.GetByIdAsync(request.NoteId, request.BookId, cancellationToken);
        if (note is null)
        {
            return Result.Failure<NoteDto>(new Error("Reading.NoteNotFound", "Note not found."));
        }

        note.Page = request.Page;
        note.Content = request.Content.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new NoteDto(note.Id, note.BookId, note.Page, note.Content, note.CreatedAt, note.UpdatedAt));
    }
}
