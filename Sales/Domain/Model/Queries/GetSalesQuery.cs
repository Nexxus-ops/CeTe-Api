using CeTe.Shared.Domain.Model;

namespace CeTe.Sales.Domain.Model.Queries;

public sealed record GetSalesQuery(DateTimeOffset? FromInclusive = null, DateTimeOffset? ToExclusive = null)
{
    public static GetSalesQuery ForLimaDates(DateOnly? from, DateOnly? to)
    {
        if (from > to)
            throw new BusinessException("The start date must be on or before the end date.", 422);

        var fromInclusive = from is { } firstDay ? LimaMidnightUtc(firstDay) : (DateTimeOffset?)null;
        var toExclusive = to is { } lastDay && lastDay < DateOnly.MaxValue
            ? LimaMidnightUtc(lastDay.AddDays(1)) : (DateTimeOffset?)null;
        return new GetSalesQuery(fromInclusive, toExclusive);
    }

    private static DateTimeOffset LimaMidnightUtc(DateOnly day) =>
        new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(-5)).ToUniversalTime();
}
