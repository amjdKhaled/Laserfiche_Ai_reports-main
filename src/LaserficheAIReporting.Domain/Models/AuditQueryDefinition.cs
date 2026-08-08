namespace LaserficheAIReporting.Domain.Models;

public sealed class AuditQueryDefinition
{
    public string RepositoryId { get; init; } = "";
    public IReadOnlyList<string> EventTypes { get; init; } = Array.Empty<string>();
    public string? UserId { get; init; }
    public string? EntryId { get; init; }
    public DateTimeOffset? FromDate { get; init; }
    public DateTimeOffset? ToDate { get; init; }
    public int? MaxResults { get; init; }
    public string? FolderPath { get; init; }
}

public static class AuditEventTypes
{
    public const string DocumentAccess = "DocumentAccess";
    public const string DocumentModified = "DocumentModified";
    public const string DocumentExported = "DocumentExported";
    public const string DocumentDeleted = "DocumentDeleted";
    public const string DocumentMoved = "DocumentMoved";
    public const string DocumentPrinted = "DocumentPrinted";
    public const string FolderAccess = "FolderAccess";
    public const string UserLogin = "UserLogin";
    public const string UserLogout = "UserLogout";
    public const string MetadataChanged = "MetadataChanged";
    public const string AnnotationAdded = "AnnotationAdded";
    public const string VersionCreated = "VersionCreated";
}
