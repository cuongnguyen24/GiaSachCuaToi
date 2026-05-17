using GiaSach.Domain.Reading;

namespace GiaSach.Application.Abstractions.Persistence;

public interface INoteRepository
{
    Task AddAsync(Note note, CancellationToken cancellationToken = default);
    Task<Note?> GetByIdAsync(Guid noteId, Guid bookId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Note note, CancellationToken cancellationToken = default);
}
