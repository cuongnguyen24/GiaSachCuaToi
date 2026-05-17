using GiaSach.Domain.Users;

namespace GiaSach.Application.Features.Auth.Dtos;

public sealed record UserDto(Guid Id, string Email, string DisplayName, UserRole Role, string? AvatarUrl);
