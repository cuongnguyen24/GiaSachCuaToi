using GiaSach.Application.Abstractions.Authentication;
using GiaSach.Application.Common.Models;
using GiaSach.Application.Features.Analytics.Dtos;
using GiaSach.Application.Features.Analytics.Queries.GetAnalyticsSummary;
using GiaSach.Application.Features.Analytics.Queries.GetMonthlyReadingActivity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiaSach.Api.Controllers.V1;

[Authorize]
public sealed class AnalyticsController(ISender sender, ICurrentUser currentUser) : BaseApiController
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponse<AnalyticsSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var summary = await sender.Send(new GetAnalyticsSummaryQuery(currentUser.UserId.Value), cancellationToken);
        return Ok(ApiResponse<AnalyticsSummaryDto>.Ok(summary, traceId: HttpContext.TraceIdentifier));
    }

    [HttpGet("monthly-activity")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<MonthlyReadingActivityDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMonthlyActivity([FromQuery] int months = 12, CancellationToken cancellationToken = default)
    {
        if (!currentUser.UserId.HasValue)
        {
            return Unauthorized(ApiResponse.Fail(["Unauthorized."], "Unauthorized.", HttpContext.TraceIdentifier));
        }

        var data = await sender.Send(new GetMonthlyReadingActivityQuery(currentUser.UserId.Value, months), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<MonthlyReadingActivityDto>>.Ok(data, traceId: HttpContext.TraceIdentifier));
    }
}
