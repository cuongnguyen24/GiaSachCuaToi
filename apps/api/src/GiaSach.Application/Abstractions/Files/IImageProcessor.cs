namespace GiaSach.Application.Abstractions.Files;

public interface IImageProcessor
{
    Task<Stream> CreateBookSpineAsync(Stream coverImage, CancellationToken cancellationToken = default);
}
