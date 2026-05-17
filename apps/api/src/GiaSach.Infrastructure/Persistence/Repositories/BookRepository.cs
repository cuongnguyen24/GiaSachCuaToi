using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Books;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Infrastructure.Persistence.Repositories;

public sealed class BookRepository(ApplicationDbContext dbContext) : IBookRepository
{
    public Task AddAsync(Book book, CancellationToken cancellationToken = default) =>
        dbContext.Books.AddAsync(book, cancellationToken).AsTask();

    public Task<Book?> GetByIdAsync(Guid userId, Guid bookId, CancellationToken cancellationToken = default) =>
        dbContext.Books.FirstOrDefaultAsync(x => x.UserId == userId && x.Id == bookId, cancellationToken);

    public Task DeleteAsync(Book book, CancellationToken cancellationToken = default)
    {
        dbContext.Books.Remove(book);
        return Task.CompletedTask;
    }

    public async Task<(IReadOnlyCollection<Book> Items, int TotalItems)> SearchAsync(
        Guid userId,
        string? search,
        BookStatus? status,
        string? category,
        string sortBy,
        bool descending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Books.AsNoTracking().Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Title.ToLower().Contains(term) ||
                x.Author.ToLower().Contains(term) ||
                (x.Category != null && x.Category.ToLower().Contains(term)));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim().ToLowerInvariant();
            query = query.Where(x => x.Category != null && x.Category.ToLower() == normalizedCategory);
        }

        query = ApplySorting(query, sortBy, descending);

        var totalItems = await query.CountAsync(cancellationToken);
        var skip = (Math.Max(page, 1) - 1) * Math.Max(pageSize, 1);

        var items = await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    private static IQueryable<Book> ApplySorting(IQueryable<Book> query, string sortBy, bool descending)
    {
        return sortBy.Trim().ToLowerInvariant() switch
        {
            "title" => descending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            "author" => descending ? query.OrderByDescending(x => x.Author) : query.OrderBy(x => x.Author),
            "rating" => descending ? query.OrderByDescending(x => x.Rating) : query.OrderBy(x => x.Rating),
            "progress" => descending
                ? query.OrderByDescending(x => x.CurrentPage * 100.0 / (x.TotalPages == 0 ? 1 : x.TotalPages))
                : query.OrderBy(x => x.CurrentPage * 100.0 / (x.TotalPages == 0 ? 1 : x.TotalPages)),
            _ => descending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt),
        };
    }
}
