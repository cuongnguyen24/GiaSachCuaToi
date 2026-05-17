using GiaSach.Domain.Books;

namespace GiaSach.Application.Abstractions.Persistence;

public interface IBookRepository
{
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Book book, CancellationToken cancellationToken = default);
    Task<(IReadOnlyCollection<Book> Items, int TotalItems)> SearchAsync(
        Guid userId,
        string? search,
        BookStatus? status,
        string? category,
        string sortBy,
        bool descending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
