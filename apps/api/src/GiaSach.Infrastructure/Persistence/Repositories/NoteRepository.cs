using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Reading;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Infrastructure.Persistence.Repositories;

public sealed class NoteRepository(ApplicationDbContext dbContext) : INoteRepository
{
    public Task AddAsync(Note note, CancellationToken cancellationToken = default) =>
        dbContext.Notes.AddAsync(note, cancellationToken).AsTask();

    public Task<Note?> GetByIdAsync(Guid noteId, Guid bookId, CancellationToken cancellationToken = default) =>
        dbContext.Notes.FirstOrDefaultAsync(x => x.Id == noteId && x.BookId == bookId, cancellationToken);

    public Task DeleteAsync(Note note, CancellationToken cancellationToken = default)
    {
        dbContext.Notes.Remove(note);
        return Task.CompletedTask;
    }
}
