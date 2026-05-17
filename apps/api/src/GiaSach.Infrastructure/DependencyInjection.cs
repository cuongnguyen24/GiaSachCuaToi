using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Files;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Abstractions.Time;
using GiaSach.Infrastructure.Authentication;
using GiaSach.Infrastructure.Files;
using GiaSach.Infrastructure.Persistence;
using GiaSach.Infrastructure.Persistence.Repositories;
using GiaSach.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GiaSach.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IOptions<JwtOptions>>(Options.Create(CreateJwtOptions(configuration)));
        services.AddSingleton<IOptions<FileStorageOptions>>(Options.Create(CreateFileStorageOptions(configuration)));

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<IImageProcessor, ImageSharpImageProcessor>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }

    private static JwtOptions CreateJwtOptions(IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtOptions.SectionName);
        return new JwtOptions
        {
            Issuer = section["Issuer"] ?? "GiaSach",
            Audience = section["Audience"] ?? "GiaSach.Web",
            Secret = section["Secret"] ?? string.Empty,
            AccessTokenMinutes = int.TryParse(section["AccessTokenMinutes"], out var accessTokenMinutes) ? accessTokenMinutes : 15,
            RefreshTokenDays = int.TryParse(section["RefreshTokenDays"], out var refreshTokenDays) ? refreshTokenDays : 30
        };
    }

    private static FileStorageOptions CreateFileStorageOptions(IConfiguration configuration)
    {
        var section = configuration.GetSection(FileStorageOptions.SectionName);
        return new FileStorageOptions
        {
            RootPath = section["RootPath"] ?? "storage",
            PublicBaseUrl = section["PublicBaseUrl"] ?? "http://localhost:5000/files"
        };
    }
}
