using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Domain.Common;
using MediatR;
using RefreshTokenEntity = GiaSach.Domain.Users.RefreshToken;

namespace GiaSach.Application.Features.Auth.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    ITokenService tokenService,
    IApplicationDbContext dbContext) : IRequestHandler<RefreshTokenCommand, Result<AuthResultDto>>
{
    public async Task<Result<AuthResultDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken);
        var tokenEntity = await refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (tokenEntity is null || tokenEntity.IsRevoked || tokenEntity.IsExpired)
        {
            return Result.Failure<AuthResultDto>(new Error("Auth.InvalidRefreshToken", "Refresh token is invalid or expired."));
        }

        var user = await userRepository.GetByIdAsync(tokenEntity.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<AuthResultDto>(new Error("Auth.UserNotFound", "User not found."));
        }

        var newTokens = tokenService.Generate(user);
        tokenEntity.RevokedAt = DateTimeOffset.UtcNow;
        tokenEntity.ReplacedByTokenHash = tokenService.HashRefreshToken(newTokens.RefreshToken);

        await refreshTokenRepository.AddAsync(new RefreshTokenEntity
        {
            UserId = user.Id,
            TokenHash = tokenEntity.ReplacedByTokenHash,
            TokenFamily = tokenEntity.TokenFamily,
            ExpiresAt = newTokens.RefreshTokenExpiresAt
        }, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new AuthResultDto(
            new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.AvatarUrl),
            new TokenDto(newTokens.AccessToken, newTokens.RefreshToken, newTokens.RefreshTokenExpiresAt)));
    }
}
