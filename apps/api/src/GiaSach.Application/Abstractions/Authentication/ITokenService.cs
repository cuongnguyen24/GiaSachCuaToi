using GiaSach.Domain.Users;

namespace GiaSach.Application.Abstractions.Authentication;

public interface ITokenService
{
    AuthTokens Generate(User user);
    string HashRefreshToken(string refreshToken);
}

public sealed record AuthTokens(string AccessToken, string RefreshToken, DateTimeOffset RefreshTokenExpiresAt, string TokenFamily);
