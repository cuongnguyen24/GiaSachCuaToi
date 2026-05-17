using GiaSach.Domain.Common;
using GiaSach.Domain.Reading;
using GiaSach.Domain.Users;

namespace GiaSach.Domain.Books;

public sealed class Book : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public string? Isbn { get; set; }
    public string? Category { get; set; }
    public string? Language { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? SpineImageUrl { get; set; }
    public BookStatus Status { get; set; } = BookStatus.WantToRead;
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public DateTimeOffset? LastReadAt { get; set; }
    public int? Rating { get; set; }
    public string? Thoughts { get; set; }
    public string? FavoriteQuote { get; set; }
    public string? MoodAfterReading { get; set; }
    public ICollection<ReadingSession> ReadingSessions { get; set; } = new List<ReadingSession>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();

    public int ProgressPercent => TotalPages <= 0 ? 0 : Math.Clamp(CurrentPage * 100 / TotalPages, 0, 100);
}
