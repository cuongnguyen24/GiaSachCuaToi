namespace GiaSach.Application.Common;

public static class DateTimeOffsetNormalizer
{
    public static DateTimeOffset? ToUtcDate(DateTimeOffset? value) =>
        value is null ? null : new DateTimeOffset(value.Value.Date, TimeSpan.Zero);
}
