using Shouldly;

using Xunit;

namespace SharedKernel.Tests;

public sealed class HasDomainEventsBaseTests
{
    [Fact]
    public void An_entity_exposes_every_domain_event_it_has_registered()
    {
        SomethingHappened earlier = new();
        SomethingHappened later = new();
        Entity sut = EntityThatHasRegistered(earlier);

        sut.Raise(later);

        sut.DomainEvents.ShouldBe([earlier, later], ignoreOrder: true);
    }

    [Fact]
    public void An_entity_exposes_no_domain_events_once_they_are_cleared()
    {
        IHasDomainEvents sut = EntityThatHasRegistered(new SomethingHappened(), new SomethingHappened());

        sut.ClearDomainEvents();

        sut.DomainEvents.ShouldBeEmpty();
    }

    private static Entity EntityThatHasRegistered(params DomainEventBase[] domainEvents)
    {
        Entity entity = new();
        foreach (DomainEventBase domainEvent in domainEvents)
        {
            entity.Raise(domainEvent);
        }

        return entity;
    }

    // An aggregate reaches the protected RegisterDomainEvent only by deriving from the base class.
    private sealed class Entity : HasDomainEventsBase
    {
        public void Raise(DomainEventBase domainEvent) => RegisterDomainEvent(domainEvent);
    }

    // When the event occurred is irrelevant to these facts.
    private sealed class SomethingHappened() : DomainEventBase(DateTimeOffset.UnixEpoch);
}
