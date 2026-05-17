using System.Security.Claims;
using GiaSach.Application.Abstractions.Authentication;

namespace GiaSach.Api.Services;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private readonly ClaimsPrincipal? _user = httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var subject = _user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _user?.FindFirstValue("sub");

            return Guid.TryParse(subject, out var userId) ? userId : null;
        }
    }

    public string? Email => _user?.FindFirstValue(ClaimTypes.Email) ?? _user?.FindFirstValue("email");
    public bool IsAuthenticated => _user?.Identity?.IsAuthenticated == true;
}
