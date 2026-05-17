namespace GiaSach.Application.Features.Auth.Dtos;

public sealed record TokenDto(string AccessToken, string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);
