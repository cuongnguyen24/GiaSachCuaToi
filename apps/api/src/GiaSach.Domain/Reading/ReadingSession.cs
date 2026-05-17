using GiaSach.Domain.Books;
using GiaSach.Domain.Common;

namespace GiaSach.Domain.Reading;

public sealed class ReadingSession : AuditableEntity
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int FromPage { get; set; }
    public int ToPage { get; set; }
    public int DurationMinutes { get; set; }
    public DateTimeOffset ReadAt { get; set; }
}
