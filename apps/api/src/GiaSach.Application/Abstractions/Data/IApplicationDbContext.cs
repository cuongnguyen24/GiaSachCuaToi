using GiaSach.Domain.Books;
using GiaSach.Domain.Files;
using GiaSach.Domain.Reading;
using GiaSach.Domain.Users;

namespace GiaSach.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }
    IQueryable<Book> Books { get; }
    IQueryable<ReadingSession> ReadingSessions { get; }
    IQueryable<Note> Notes { get; }
    IQueryable<Quote> Quotes { get; }
    IQueryable<StoredFile> StoredFiles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
