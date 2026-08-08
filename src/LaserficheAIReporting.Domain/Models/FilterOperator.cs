namespace LaserficheAIReporting.Domain.Models;

public enum FilterOperator
{
    // Text
    Equals = 0,
    NotEquals = 1,
    Contains = 2,
    StartsWith = 3,
    EndsWith = 4,
    IsEmpty = 5,
    IsNotEmpty = 6,

    // Numeric
    GreaterThan = 10,
    GreaterThanOrEqual = 11,
    LessThan = 12,
    LessThanOrEqual = 13,
    Between = 14,

    // Date
    Before = 20,
    After = 21,
    Today = 22,
    ThisWeek = 23,
    ThisMonth = 24,
    ThisYear = 25,
    LastDays = 26,
    NextDays = 27,

    // List
    In = 30,
    NotIn = 31
}
