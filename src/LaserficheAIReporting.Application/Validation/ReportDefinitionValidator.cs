using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Validation;

public static class ReportDefinitionValidator
{
    private static readonly Dictionary<FieldDataType, IReadOnlyList<FilterOperator>> AllowedOperators = new()
    {
        [FieldDataType.Text] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals, FilterOperator.Contains,
            FilterOperator.StartsWith, FilterOperator.EndsWith, FilterOperator.IsEmpty,
            FilterOperator.IsNotEmpty
        },
        [FieldDataType.Number] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals, FilterOperator.GreaterThan,
            FilterOperator.GreaterThanOrEqual, FilterOperator.LessThan,
            FilterOperator.LessThanOrEqual, FilterOperator.Between
        },
        [FieldDataType.Decimal] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals, FilterOperator.GreaterThan,
            FilterOperator.GreaterThanOrEqual, FilterOperator.LessThan,
            FilterOperator.LessThanOrEqual, FilterOperator.Between
        },
        [FieldDataType.Date] = new[]
        {
            FilterOperator.Equals, FilterOperator.Before, FilterOperator.After,
            FilterOperator.Between, FilterOperator.Today, FilterOperator.ThisWeek,
            FilterOperator.ThisMonth, FilterOperator.ThisYear, FilterOperator.LastDays,
            FilterOperator.NextDays
        },
        [FieldDataType.DateTime] = new[]
        {
            FilterOperator.Equals, FilterOperator.Before, FilterOperator.After,
            FilterOperator.Between, FilterOperator.Today, FilterOperator.ThisWeek,
            FilterOperator.ThisMonth, FilterOperator.ThisYear, FilterOperator.LastDays,
            FilterOperator.NextDays
        },
        [FieldDataType.Boolean] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals
        },
        [FieldDataType.List] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals,
            FilterOperator.In, FilterOperator.NotIn
        },
        [FieldDataType.MultiValue] = new[]
        {
            FilterOperator.Contains, FilterOperator.In, FilterOperator.NotIn
        },
        [FieldDataType.User] = new[]
        {
            FilterOperator.Equals, FilterOperator.NotEquals
        }
    };

    public sealed class ValidationResult
    {
        public bool IsValid { get; init; }
        public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
    }

    public static ValidationResult Validate(ReportDefinition definition)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(definition.Name))
            errors.Add("Report name is required.");

        if (string.IsNullOrWhiteSpace(definition.RepositoryId))
            errors.Add("Repository ID is required.");

        if (definition.Fields.Count == 0)
            errors.Add("At least one field must be selected.");

        foreach (var filter in definition.Filters)
        {
            if (string.IsNullOrWhiteSpace(filter.FieldId))
            {
                errors.Add("A filter is missing a field ID.");
                continue;
            }

            if (!IsOperatorValidForType(filter.FieldDataType, filter.Operator))
                errors.Add($"Operator '{filter.Operator}' is not valid for field '{filter.FieldName}' of type '{filter.FieldDataType}'.");

            if (RequiresValue(filter.Operator) && string.IsNullOrWhiteSpace(filter.Value))
                errors.Add($"Filter on '{filter.FieldName}' requires a value.");

            if (filter.Operator == FilterOperator.Between &&
                (string.IsNullOrWhiteSpace(filter.Value) || string.IsNullOrWhiteSpace(filter.ValueEnd)))
                errors.Add($"Filter on '{filter.FieldName}' using Between requires both start and end values.");
        }

        foreach (var grouping in definition.Groupings)
        {
            if (string.IsNullOrWhiteSpace(grouping.FieldId))
                errors.Add("A grouping is missing a field ID.");
        }

        foreach (var sort in definition.Sorting)
        {
            if (string.IsNullOrWhiteSpace(sort.FieldId))
                errors.Add("A sort is missing a field ID.");
        }

        return new ValidationResult { IsValid = errors.Count == 0, Errors = errors };
    }

    public static bool IsOperatorValidForType(FieldDataType dataType, FilterOperator op)
    {
        if (AllowedOperators.TryGetValue(dataType, out var allowed))
            return allowed.Contains(op);
        return false;
    }

    public static IReadOnlyList<FilterOperator> GetAllowedOperators(FieldDataType dataType)
    {
        return AllowedOperators.TryGetValue(dataType, out var ops)
            ? ops
            : Array.Empty<FilterOperator>();
    }

    private static bool RequiresValue(FilterOperator op) => op is not (
        FilterOperator.IsEmpty or
        FilterOperator.IsNotEmpty or
        FilterOperator.Today or
        FilterOperator.ThisWeek or
        FilterOperator.ThisMonth or
        FilterOperator.ThisYear
    );
}
