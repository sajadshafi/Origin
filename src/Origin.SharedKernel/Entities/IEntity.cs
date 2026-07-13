namespace Origin.SharedKernel.Entities;

public interface IEntity
{
    object Id { get; }
    DateTime CreatedOn { get; }
    DateTime? ModifiedOn { get; }
    IReadOnlyCollection<object> DomainEvents { get; }
    void ClearDomainEvents();
}

public interface IEntity<out TId> : IEntity
{
    new TId Id { get; }
}
