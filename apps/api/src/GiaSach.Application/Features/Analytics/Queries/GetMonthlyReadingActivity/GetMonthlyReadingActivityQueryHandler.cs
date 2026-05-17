using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Features.Analytics.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Application.Features.Analytics.Queries.GetMonthlyReadingActivity;

public sealed class GetMonthlyReadingActivityQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetMonthlyReadingActivityQuery, IReadOnlyCollection<MonthlyReadingActivityDto>>
{
    public async Task<IReadOnlyCollection<MonthlyReadingActivityDto>> Handle(GetMonthlyReadingActivityQuery request, CancellationToken cancellationToken)
    {
        var fromDate = DateTimeOffset.UtcNow.Date.AddMonths(-Math.Max(1, request.Months) + 1);
        var userId = request.UserId;

        var aggregates = await dbContext.ReadingSessions
            .Where(session => session.Book.UserId == userId && session.ReadAt >= fromDate)
            .GroupBy(session => new { session.ReadAt.Year, session.ReadAt.Month })
            .Select(group => new MonthlyReadingActivityDto(
                group.Key.Year,
                group.Key.Month,
                group.Count(),
                group.Sum(session => session.ToPage > session.FromPage ? session.ToPage - session.FromPage : 0)))
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync(cancellationToken);

        return aggregates;
    }
}
