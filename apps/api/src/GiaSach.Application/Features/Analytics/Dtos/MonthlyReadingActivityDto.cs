namespace GiaSach.Application.Features.Analytics.Dtos;

public sealed record MonthlyReadingActivityDto(
    int Year,
    int Month,
    int SessionsCount,
    int PagesRead);
