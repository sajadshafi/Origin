using System.ComponentModel.DataAnnotations.Schema;

namespace Origin.SharedKernel.Entities;

public abstract class BaseEntity<TId> : IEntity<TId>, IAuditable
{
    public TId Id { get; protected set; } = default!;

    object IEntity.Id => Id!;

    public DateTime CreatedOn { get; private set; }
    public DateTime? ModifiedOn { get; private set; }

    private readonly List<object> _domainEvents = [];

    [NotMapped]
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(object domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
