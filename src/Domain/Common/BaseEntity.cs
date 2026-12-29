namespace Domain.Common;

public abstract class BaseEntity
{
    // private Guid _id;
    // private DateTime _createdAt;
    // private DateTime _updatedAt;
    protected BaseEntity()
    {
        DateTime now = CustomDateTime.Now;

        Id = Guid.NewGuid();
        CreatedAt = now;
        UpdatedAt = now;
    }

    // TODO: в настройке EF указать ValueGeneratedNever() для Id: его создаёт Domain,
    // иначе EF примет новый RawSource за существующий (UPDATE вместо INSERT).
    public Guid Id { get; private init; }
    public DateTime CreatedAt { get; private init; }
    public DateTime UpdatedAt { get; private set; }
}