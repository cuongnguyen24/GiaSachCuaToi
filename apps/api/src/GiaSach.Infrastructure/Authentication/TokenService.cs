using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Domain.Users;
using Microsoft.Extensions.Options;

namespace GiaSach.Infrastructure.Authentication;

public sealed class TokenService(
    IJwtTokenGenerator jwtTokenGenerator,
    IOptions<JwtOptions> jwtOptions) : ITokenService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public AuthTokens Generate(User user)
    {
        var accessToken = jwtTokenGenerator.GenerateAccessToken(user);
        var refreshToken = jwtTokenGenerator.GenerateRefreshToken();
        var refreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);
        var tokenFamily = Guid.NewGuid().ToString("N");

        return new AuthTokens(accessToken, refreshToken, refreshTokenExpiresAt, tokenFamily);
    }

    public string HashRefreshToken(string refreshToken) => jwtTokenGenerator.HashToken(refreshToken);
}
