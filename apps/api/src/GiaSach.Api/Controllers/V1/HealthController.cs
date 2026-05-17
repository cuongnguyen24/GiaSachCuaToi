using GiaSach.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace GiaSach.Api.Controllers.V1;

public sealed class HealthController : BaseApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            service = "GiaSach.Api",
            status = "Healthy",
            utcNow = DateTimeOffset.UtcNow
        }, traceId: HttpContext.TraceIdentifier));
    }
}
