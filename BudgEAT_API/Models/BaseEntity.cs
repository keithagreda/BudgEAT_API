namespace BudgEAT_API.Models;

public abstract class BaseEntity
{
    public Ulid Id { get; set; }
    public DateTimeOffset CreationTime { get; set; } = DateTimeOffset.UtcNow;
    public Ulid CreatorUserId { get; set; }
    public DateTimeOffset? LastModificationTime { get; set; }
    public Ulid? LastModifiedByUserId { get; set; }
    public DateTimeOffset? DeletionTime { get; set; }
    public Ulid? DeletedByUserId { get; set; }
}