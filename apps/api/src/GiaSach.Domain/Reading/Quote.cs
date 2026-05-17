using GiaSach.Domain.Books;
using GiaSach.Domain.Common;

namespace GiaSach.Domain.Reading;

public sealed class Quote : AuditableEntity
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int? Page { get; set; }
    public string Content { get; set; } = string.Empty;
}
