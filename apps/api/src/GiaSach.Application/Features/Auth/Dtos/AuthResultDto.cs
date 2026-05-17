namespace GiaSach.Application.Features.Auth.Dtos;

public sealed record AuthResultDto(UserDto User, TokenDto Tokens);
