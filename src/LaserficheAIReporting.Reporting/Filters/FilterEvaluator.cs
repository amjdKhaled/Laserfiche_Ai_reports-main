using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Reporting.Filters;

public static class FilterEvaluator
{
    public static bool Evaluate(DocumentEntry entry, ReportFilter filter)
    {
        entry.FieldValues.TryGetValue(filter.FieldName, out var rawValue);
        var value = rawValue?.Trim();

        return filter.Operator switch
        {
            FilterOperator.IsEmpty => string.IsNullOrWhiteSpace(value),
            FilterOperator.IsNotEmpty => !string.IsNullOrWhiteSpace(value),
            FilterOperator.Today => EvaluateDate(value, DateTimeOffset.UtcNow.Date, DateTimeOffset.UtcNow.Date),
            FilterOperator.ThisWeek => EvaluateDateRange(value,
                GetStartOfWeek(DateTimeOffset.UtcNow), DateTimeOffset.UtcNow),
            FilterOperator.ThisMonth => EvaluateDateRange(value,
                new DateTimeOffset(DateTimeOffset.UtcNow.Year, DateTimeOffset.UtcNow.Month, 1, 0, 0, 0, TimeSpan.Zero),
                DateTimeOffset.UtcNow),
            FilterOperator.ThisYear => EvaluateDateRange(value,
                new DateTimeOffset(DateTimeOffset.UtcNow.Year, 1, 1, 0, 0, 0, TimeSpan.Zero),
                DateTimeOffset.UtcNow),
            FilterOperator.LastDays => EvaluateDateRange(value,
                DateTimeOffset.UtcNow.AddDays(-ParseDouble(filter.Value)), DateTimeOffset.UtcNow),
            FilterOperator.NextDays => EvaluateDateRange(value,
                DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(ParseDouble(filter.Value))),
            _ => EvaluateTyped(value, filter)
        };
    }

    private static bool EvaluateTyped(string? value, ReportFilter filter)
    {
        return filter.FieldDataType switch
        {
            FieldDataType.Text => EvaluateText(value, filter),
            FieldDataType.Number or FieldDataType.Decimal => EvaluateNumeric(value, filter),
            FieldDataType.Date or FieldDataType.DateTime => EvaluateDateFilter(value, filter),
            FieldDataType.Boolean => EvaluateBoolean(value, filter),
            FieldDataType.List or FieldDataType.MultiValue => EvaluateList(value, filter),
            _ => EvaluateText(value, filter)
        };
    }

    private static bool EvaluateText(string? value, ReportFilter filter) =>
        filter.Operator switch
        {
            FilterOperator.Equals => string.Equals(value, filter.Value, StringComparison.OrdinalIgnoreCase),
            FilterOperator.NotEquals => !string.Equals(value, filter.Value, StringComparison.OrdinalIgnoreCase),
            FilterOperator.Contains => value?.Contains(filter.Value ?? "", StringComparison.OrdinalIgnoreCase) ?? false,
            FilterOperator.StartsWith => value?.StartsWith(filter.Value ?? "", StringComparison.OrdinalIgnoreCase) ?? false,
            FilterOperator.EndsWith => value?.EndsWith(filter.Value ?? "", StringComparison.OrdinalIgnoreCase) ?? false,
            _ => false
        };

    private static bool EvaluateNumeric(string? value, ReportFilter filter)
    {
        if (!decimal.TryParse(value, out var num)) return false;
        var compareVal = ParseDecimal(filter.Value);
        return filter.Operator switch
        {
            FilterOperator.Equals => num == compareVal,
            FilterOperator.NotEquals => num != compareVal,
            FilterOperator.GreaterThan => num > compareVal,
            FilterOperator.GreaterThanOrEqual => num >= compareVal,
            FilterOperator.LessThan => num < compareVal,
            FilterOperator.LessThanOrEqual => num <= compareVal,
            FilterOperator.Between => num >= compareVal && num <= ParseDecimal(filter.ValueEnd),
            _ => false
        };
    }

    private static bool EvaluateDateFilter(string? value, ReportFilter filter)
    {
        if (!DateTimeOffset.TryParse(value, out var date)) return false;
        var filterDate = ParseDate(filter.Value);
        var filterDateEnd = ParseDate(filter.ValueEnd);
        return filter.Operator switch
        {
            FilterOperator.Equals => date.Date == filterDate?.Date,
            FilterOperator.Before => date < filterDate,
            FilterOperator.After => date > filterDate,
            FilterOperator.Between => filterDate.HasValue && filterDateEnd.HasValue &&
                                      date >= filterDate && date <= filterDateEnd,
            _ => false
        };
    }

    private static bool EvaluateBoolean(string? value, ReportFilter filter)
    {
        var boolVal = value?.ToLowerInvariant() is "true" or "yes" or "1";
        var filterBool = filter.Value?.ToLowerInvariant() is "true" or "yes" or "1";
        return filter.Operator switch
        {
            FilterOperator.Equals => boolVal == filterBool,
            FilterOperator.NotEquals => boolVal != filterBool,
            _ => false
        };
    }

    private static bool EvaluateList(string? value, ReportFilter filter)
    {
        return filter.Operator switch
        {
            FilterOperator.Equals => string.Equals(value, filter.Value, StringComparison.OrdinalIgnoreCase),
            FilterOperator.NotEquals => !string.Equals(value, filter.Value, StringComparison.OrdinalIgnoreCase),
            FilterOperator.In => filter.Values.Any(v => string.Equals(value, v, StringComparison.OrdinalIgnoreCase)),
            FilterOperator.NotIn => !filter.Values.Any(v => string.Equals(value, v, StringComparison.OrdinalIgnoreCase)),
            FilterOperator.Contains => filter.Values.Any(v => value?.Contains(v, StringComparison.OrdinalIgnoreCase) ?? false),
            _ => false
        };
    }

    private static bool EvaluateDate(string? value, DateTimeOffset start, DateTimeOffset end)
    {
        if (!DateTimeOffset.TryParse(value, out var date)) return false;
        return date.Date >= start.Date && date.Date <= end.Date;
    }

    private static bool EvaluateDateRange(string? value, DateTimeOffset start, DateTimeOffset end)
    {
        if (!DateTimeOffset.TryParse(value, out var date)) return false;
        return date >= start && date <= end;
    }

    private static DateTimeOffset GetStartOfWeek(DateTimeOffset dt)
    {
        int diff = (7 + (dt.DayOfWeek - DayOfWeek.Monday)) % 7;
        return dt.AddDays(-diff).Date;
    }

    private static decimal ParseDecimal(string? s) =>
        decimal.TryParse(s, out var d) ? d : 0;

    private static double ParseDouble(string? s) =>
        double.TryParse(s, out var d) ? d : 0;

    private static DateTimeOffset? ParseDate(string? s) =>
        DateTimeOffset.TryParse(s, out var d) ? d : null;
}
