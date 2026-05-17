using GiaSach.Application.Abstractions.Files;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace GiaSach.Infrastructure.Files;

public sealed class ImageSharpImageProcessor : IImageProcessor
{
    public async Task<Stream> CreateBookSpineAsync(Stream coverImage, CancellationToken cancellationToken = default)
    {
        using var image = await Image.LoadAsync<Rgba32>(coverImage, cancellationToken);
        image.Mutate(context => context.Resize(new ResizeOptions
        {
            Size = new Size(48, 320),
            Mode = ResizeMode.Crop
        }));

        var output = new MemoryStream();
        await image.SaveAsync(output, new PngEncoder(), cancellationToken);
        output.Position = 0;
        return output;
    }
}
