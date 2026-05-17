using GiaSach.Api;
using GiaSach.Api.Middleware;
using GiaSach.Infrastructure.Files;
using Microsoft.Extensions.FileProviders;

namespace GiaSach.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseHttpsRedirection();
        }

        app.UseCors(CorsPolicies.WebApp);

        var fileStorage = app.Configuration.GetSection(FileStorageOptions.SectionName).Get<FileStorageOptions>()
            ?? new FileStorageOptions();
        var storageRoot = Path.IsPathRooted(fileStorage.RootPath)
            ? fileStorage.RootPath
            : Path.Combine(app.Environment.ContentRootPath, fileStorage.RootPath);
        Directory.CreateDirectory(storageRoot);
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(storageRoot),
            RequestPath = "/files",
        });

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}
