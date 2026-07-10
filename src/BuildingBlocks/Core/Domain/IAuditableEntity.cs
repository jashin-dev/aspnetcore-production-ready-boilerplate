namespace Core.Domain;

public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; }
    string? CreatedBy { get; }
    DateTimeOffset? LastModifiedAt { get; }
    string? LastModifiedBy { get; }
}
