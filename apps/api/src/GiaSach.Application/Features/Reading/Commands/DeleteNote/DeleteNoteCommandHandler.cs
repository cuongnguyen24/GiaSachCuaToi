using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Reading.Commands.DeleteNote;

public sealed class DeleteNoteCommandHandler(
    IBookRepository bookRepository,
    INoteRepository noteRepository,
    IApplicationDbContext dbContext) : IRequestHandler<DeleteNoteCommand, Result>
{
    public async Task<Result> Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetByIdAsync(request.UserId, request.BookId, cancellationToken);
        if (book is null)
        {
            return Result.Failure(new Error("Reading.BookNotFound", "Book not found."));
        }

        var note = await noteRepository.GetByIdAsync(request.NoteId, request.BookId, cancellationToken);
        if (note is null)
        {
            return Result.Failure(new Error("Reading.NoteNotFound", "Note not found."));
        }

        await noteRepository.DeleteAsync(note, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
