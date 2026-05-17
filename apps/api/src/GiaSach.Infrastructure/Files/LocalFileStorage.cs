using GiaSach.Application.Abstractions.Files;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace GiaSach.Infrastructure.Files;

public sealed class LocalFileStorage(IOptions<FileStorageOptions> options, IHostEnvironment hostEnvironment) : IFileStorage
{
    private readonly FileStorageOptions _options = options.Value;

    public async Task<StoredFileResult> SaveAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var safeFileName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var root = ResolveStorageRoot();
        Directory.CreateDirectory(root);

        var storagePath = Path.Combine(root, safeFileName);
        await using var fileStream = File.Create(storagePath);
        await stream.CopyToAsync(fileStream, cancellationToken);

        var publicUrl = $"{_options.PublicBaseUrl.TrimEnd('/')}/{safeFileName}";
        return new StoredFileResult(storagePath, publicUrl, fileStream.Length);
    }

    internal string ResolveStorageRoot() =>
        Path.IsPathRooted(_options.RootPath)
            ? _options.RootPath
            : Path.Combine(hostEnvironment.ContentRootPath, _options.RootPath);
}
