using GiaSach.Application.Abstractions.Data;
using GiaSach.Domain.Books;
using GiaSach.Domain.Common;
using GiaSach.Domain.Files;
using GiaSach.Domain.Reading;
using GiaSach.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<ReadingSession> ReadingSessions => Set<ReadingSession>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();

    IQueryable<User> IApplicationDbContext.Users => Users;
    IQueryable<Book> IApplicationDbContext.Books => Books;
    IQueryable<ReadingSession> IApplicationDbContext.ReadingSessions => ReadingSessions;
    IQueryable<Note> IApplicationDbContext.Notes => Notes;
    IQueryable<Quote> IApplicationDbContext.Quotes => Quotes;
    IQueryable<StoredFile> IApplicationDbContext.StoredFiles => StoredFiles;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
