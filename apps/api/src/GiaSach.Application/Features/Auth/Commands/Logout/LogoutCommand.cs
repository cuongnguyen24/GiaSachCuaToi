using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Auth.Commands.Logout;

public sealed record LogoutCommand(Guid UserId, string? RefreshToken) : IRequest<Result>;
