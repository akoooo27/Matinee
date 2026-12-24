namespace SharedKernel;

public abstract class DomainEventBase : IDomainEvent
{
    protected DomainEventBase(DateTimeOffset occurredAt)
    {
        OccurredAt = occurredAt;
    }

    public DateTimeOffset OccurredAt { get; }
}
