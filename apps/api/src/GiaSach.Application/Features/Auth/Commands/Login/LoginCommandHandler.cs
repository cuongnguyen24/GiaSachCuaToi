using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Domain.Common;
using MediatR;
using RefreshTokenEntity = GiaSach.Domain.Users.RefreshToken;

namespace GiaSach.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IApplicationDbContext dbContext) : IRequestHandler<LoginCommand, Result<AuthResultDto>>
{
    public async Task<Result<AuthResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result.Failure<AuthResultDto>(new Error("Auth.InvalidCredentials", "Invalid email or password."));
        }

        var tokens = tokenService.Generate(user);
        await refreshTokenRepository.AddAsync(new RefreshTokenEntity
        {
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(tokens.RefreshToken),
            TokenFamily = tokens.TokenFamily,
            ExpiresAt = tokens.RefreshTokenExpiresAt
        }, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new AuthResultDto(
            new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.AvatarUrl),
            new TokenDto(tokens.AccessToken, tokens.RefreshToken, tokens.RefreshTokenExpiresAt)));
    }
}
