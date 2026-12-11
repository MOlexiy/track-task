namespace TrackTask.Domain.Common;

/// <summary>
/// Base class for all domain entities with a strongly-typed GUID primary key.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

/// <summary>
/// Contract for entities that track creation and last modification timestamps in UTC.
/// </summary>
public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; set; }
    DateTimeOffset UpdatedAt { get; set; }
}
