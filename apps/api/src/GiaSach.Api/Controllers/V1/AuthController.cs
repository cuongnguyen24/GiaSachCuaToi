using GiaSach.Api.Contracts.Auth;
using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Auth.Commands.Login;
using GiaSach.Application.Features.Auth.Commands.Logout;
using GiaSach.Application.Features.Auth.Commands.RefreshToken;
using GiaSach.Application.Features.Auth.Commands.Register;
using GiaSach.Application.Features.Auth.Dtos;
using GiaSach.Application.Features.Auth.Queries;
using GiaSach.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiaSach.Api.Controllers.V1;

public sealed class AuthController(ISender sender, ICurrentUser currentUser) : BaseApiController
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(request.Email, request.Password, request.DisplayName), cancellationToken);
        return result.IsFailure
            ? BadRequest(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<AuthResultDto>.Ok(result.Value, "Registered successfully.", HttpContext.TraceIdentifier));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        return result.IsFailure
            ? Unauthorized(ApiResponse.Fail([result.Error.Message], "Unauthorized.", HttpContext.TraceIdentifier))
            : Ok(ApiResponse<AuthResultDto>.Ok(result.Value, "Logged in successfully.", HttpContext.TraceIdentifier));
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RefreshTokenCommand(request.RefreshToken), cancellationToken);
        return result.IsFailure
            ? Unauthorized(ApiResponse.Fail([result.Error.Message], "Unauthorized.", HttpContext.TraceIdentifier))
            : Ok(ApiResponse<AuthResultDto>.Ok(result.Value, "Token refreshed successfully.", HttpContext.TraceIdentifier));
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new GetCurrentUserQuery(currentUser.UserId.Value), cancellationToken);
        return result.IsFailure
            ? NotFound(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse<UserDto>.Ok(result.Value, traceId: HttpContext.TraceIdentifier));
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest? request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var result = await sender.Send(new LogoutCommand(currentUser.UserId.Value, request?.RefreshToken), cancellationToken);
        return result.IsFailure
            ? BadRequest(ApiResponse.Fail([result.Error.Message], traceId: HttpContext.TraceIdentifier))
            : Ok(ApiResponse.Ok("Logged out successfully.", HttpContext.TraceIdentifier));
    }

    [HttpGet("admin-check")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult AdminCheck()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            role = UserRole.Admin.ToString(),
            message = "Admin access granted."
        }, traceId: HttpContext.TraceIdentifier));
    }
}
