using GiaSach.Application.Features.Analytics.Dtos;
using MediatR;

namespace GiaSach.Application.Features.Analytics.Queries.GetAnalyticsSummary;

public sealed record GetAnalyticsSummaryQuery(Guid UserId) : IRequest<AnalyticsSummaryDto>;
