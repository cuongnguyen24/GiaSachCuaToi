using GiaSach.Application.Abstractions.Data;
using GiaSach.Application.Features.Analytics.Dtos;
using GiaSach.Domain.Books;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiaSach.Application.Features.Analytics.Queries.GetAnalyticsSummary;

public sealed class GetAnalyticsSummaryQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetAnalyticsSummaryQuery, AnalyticsSummaryDto>
{
    public async Task<AnalyticsSummaryDto> Handle(GetAnalyticsSummaryQuery request, CancellationToken cancellationToken)
    {
        var userId = request.UserId;

        var totalBooksTask = dbContext.Books.CountAsync(book => book.UserId == userId, cancellationToken);
        var completedBooksTask = dbContext.Books.CountAsync(
            book => book.UserId == userId && book.Status == BookStatus.Completed, cancellationToken);
        var readingBooksTask = dbContext.Books.CountAsync(
            book => book.UserId == userId && book.Status == BookStatus.Reading, cancellationToken);

        var totalPagesReadTask = dbContext.ReadingSessions
            .Where(session => session.Book.UserId == userId)
            .SumAsync(session => session.ToPage > session.FromPage ? session.ToPage - session.FromPage : 0, cancellationToken);

        var topCategoryTask = dbContext.Books
            .Where(book => book.UserId == userId && book.Category != null && book.Category != string.Empty)
            .GroupBy(book => book.Category!)
            .Select(group => new { Category = group.Key, Count = group.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Category)
            .Select(x => x.Category)
            .FirstOrDefaultAsync(cancellationToken);

        var activityDatesTask = dbContext.ReadingSessions
            .Where(session => session.Book.UserId == userId)
            .Select(session => session.ReadAt.Date)
            .Distinct()
            .OrderByDescending(date => date)
            .ToListAsync(cancellationToken);

        await Task.WhenAll(
            totalBooksTask, completedBooksTask, readingBooksTask, totalPagesReadTask, topCategoryTask, activityDatesTask);

        var streak = CalculateReadingStreak(activityDatesTask.Result);

        return new AnalyticsSummaryDto(
            totalBooksTask.Result,
            completedBooksTask.Result,
            readingBooksTask.Result,
            totalPagesReadTask.Result,
            streak,
            topCategoryTask.Result);
    }

    private static int CalculateReadingStreak(IReadOnlyList<DateTime> activityDatesDescending)
    {
        if (activityDatesDescending.Count == 0)
        {
            return 0;
        }

        var today = DateTime.UtcNow.Date;
        var expected = activityDatesDescending[0].Date == today
            ? today
            : activityDatesDescending[0].Date == today.AddDays(-1)
                ? today.AddDays(-1)
                : DateTime.MinValue.Date;

        if (expected == DateTime.MinValue.Date)
        {
            return 0;
        }

        var streak = 0;
        foreach (var date in activityDatesDescending)
        {
            if (date.Date != expected)
            {
                break;
            }

            streak++;
            expected = expected.AddDays(-1);
        }

        return streak;
    }
}
