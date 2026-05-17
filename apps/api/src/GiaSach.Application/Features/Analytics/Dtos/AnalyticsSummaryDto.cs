namespace GiaSach.Application.Features.Analytics.Dtos;

public sealed record AnalyticsSummaryDto(
    int TotalBooks,
    int CompletedBooks,
    int ReadingBooks,
    int TotalPagesRead,
    int ReadingStreak,
    string? TopCategory);
