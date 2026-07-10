namespace Core.Domain;

public abstract class BaseEntity<TId> : IEntity<TId>, IHasDomainEvents
{
    public TId Id { get; protected set; } = default!;
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;
    protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
