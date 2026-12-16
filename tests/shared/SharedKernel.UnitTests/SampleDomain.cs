namespace SharedKernel.UnitTests;

internal sealed class SampleEvent(DateTimeOffset occurredAt) : DomainEventBase(occurredAt);

internal sealed class SampleEntity : EntityBase
{
    public void Raise(params DomainEventBase[] domainEvents)
    {
        foreach (DomainEventBase domainEvent in domainEvents)
        {
            RegisterDomainEvent(domainEvent);
        }
    }
}
