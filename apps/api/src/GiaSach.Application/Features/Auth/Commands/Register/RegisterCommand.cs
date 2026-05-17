using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Domain.Common;
using MediatR;

namespace GiaSach.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(string Email, string Password, string DisplayName) : IRequest<Result<AuthResultDto>>;
