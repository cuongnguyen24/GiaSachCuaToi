namespace GiaSach.Application.Abstractions.Files;

public interface IFileStorage
{
    Task<StoredFileResult> SaveAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default);
}

public sealed record StoredFileResult(string StoragePath, string PublicUrl, long SizeBytes);
