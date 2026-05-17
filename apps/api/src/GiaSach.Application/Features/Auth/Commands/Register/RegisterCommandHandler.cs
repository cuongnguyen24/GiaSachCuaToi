using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Abstractions.Persistence;
using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Domain.Common;
using GiaSach.Domain.Users;
using MediatR;
using RefreshTokenEntity = GiaSach.Domain.Users.RefreshToken;

namespace GiaSach.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IApplicationDbContext dbContext) : IRequestHandler<RegisterCommand, Result<AuthResultDto>>
{
    public async Task<Result<AuthResultDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return Result.Failure<AuthResultDto>(new Error("Auth.EmailAlreadyExists", "Email is already registered."));
        }

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            DisplayName = request.DisplayName.Trim(),
            Role = UserRole.User
        };

        await userRepository.AddAsync(user, cancellationToken);

        var tokens = tokenService.Generate(user);
        await refreshTokenRepository.AddAsync(new RefreshTokenEntity
        {
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(tokens.RefreshToken),
            TokenFamily = tokens.TokenFamily,
            ExpiresAt = tokens.RefreshTokenExpiresAt
        }, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = new AuthResultDto(
            new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.AvatarUrl),
            new TokenDto(tokens.AccessToken, tokens.RefreshToken, tokens.RefreshTokenExpiresAt));

        return Result.Success(dto);
    }
}
