namespace GiaSach.Infrastructure.Files;

public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";
    public string RootPath { get; init; } = "storage";
    public string PublicBaseUrl { get; init; } = "http://localhost:5000/files";
}
