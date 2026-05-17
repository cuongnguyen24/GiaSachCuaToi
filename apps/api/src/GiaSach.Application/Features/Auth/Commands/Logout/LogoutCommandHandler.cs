using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Auth.Commands.Logout;

public sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    ITokenService tokenService,
    IApplicationDbContext dbContext) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var tokenHash = tokenService.HashRefreshToken(request.RefreshToken);
            var tokenEntity = await refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

            if (tokenEntity is not null && tokenEntity.UserId == request.UserId && !tokenEntity.IsRevoked)
            {
                tokenEntity.RevokedAt = DateTimeOffset.UtcNow;
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return Result.Success();
        }

        var activeTokens = await refreshTokenRepository.GetActiveByUserIdAsync(request.UserId, cancellationToken);
        foreach (var token in activeTokens)
        {
            token.RevokedAt = DateTimeOffset.UtcNow;
        }

        if (activeTokens.Count > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
