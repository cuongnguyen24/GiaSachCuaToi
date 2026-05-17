using GiaSach.Application.Features.Analytics.Dtos;
using MediatR;

namespace GiaSach.Application.Features.Analytics.Queries.GetMonthlyReadingActivity;

public sealed record GetMonthlyReadingActivityQuery(Guid UserId, int Months = 12)
    : IRequest<IReadOnlyCollection<MonthlyReadingActivityDto>>;
