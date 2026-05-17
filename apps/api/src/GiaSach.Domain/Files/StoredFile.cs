using GiaSach.Domain.Common;
using GiaSach.Domain.Users;

namespace GiaSach.Domain.Files;

public sealed class StoredFile : AuditableEntity
{
    public Guid OwnerUserId { get; set; }
    public User OwnerUser { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string PublicUrl { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}
