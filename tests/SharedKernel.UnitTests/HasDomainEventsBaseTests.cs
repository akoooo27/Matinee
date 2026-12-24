using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public sealed class HasDomainEventsBaseTests
{
    [Fact]
    public void A_new_entity_has_no_domain_events()
    {
        // Arrange
        TestEntity sut = new();

        // Act
        IReadOnlyCollection<IDomainEvent> events = sut.DomainEvents;

        // Assert
        events.ShouldBeEmpty();
    }

    [Fact]
    public void A_domain_event_is_registered_only_on_its_own_entity()
    {
        // Arrange
        TestDomainEvent existingEvent = new(DateTimeOffset.UnixEpoch);
        TestEntity otherEntity = CreateEntityWith(existingEvent);
        TestDomainEvent newEvent = new(DateTimeOffset.UnixEpoch.AddMinutes(1));
        TestEntity sut = new();

        // Act
        sut.Register(newEvent);

        // Assert
        sut.DomainEvents.ShouldHaveSingleItem().ShouldBe(newEvent);

        otherEntity.DomainEvents.ShouldHaveSingleItem().ShouldBe(existingEvent);
    }

    [Fact]
    public void An_entity_retains_all_registered_domain_events()
    {
        // Arrange
        TestDomainEvent first = new(DateTimeOffset.UnixEpoch);
        TestDomainEvent second = new(DateTimeOffset.UnixEpoch.AddMinutes(1));
        TestEntity sut = CreateEntityWith(first);

        // Act
        sut.Register(second);

        // Assert
        sut.DomainEvents.ShouldBe([second, first], ignoreOrder: true);
    }

    [Fact]
    public void Clearing_domain_events_removes_all_registered_events()
    {
        // Arrange
        TestEntity sut = CreateEntityWith(new TestDomainEvent(DateTimeOffset.UnixEpoch));
        sut.Register(new TestDomainEvent(DateTimeOffset.UnixEpoch.AddMinutes(1)));

        // Act
        sut.ClearDomainEvents();

        // Assert
        sut.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void An_entity_keeps_only_new_events_after_its_previous_events_are_cleared()
    {
        // Arrange
        TestEntity sut = CreateEntityWith(new TestDomainEvent(DateTimeOffset.UnixEpoch));
        sut.ClearDomainEvents();
        TestDomainEvent newEvent = new(DateTimeOffset.UnixEpoch.AddMinutes(1));

        // Act
        sut.Register(newEvent);

        // Assert
        sut.DomainEvents.ShouldHaveSingleItem().ShouldBe(newEvent);
    }

    [Fact]
    public void A_caller_cannot_register_events_through_the_exposed_collection()
    {
        // Arrange
        TestDomainEvent registered = new(DateTimeOffset.UnixEpoch);
        TestDomainEvent unregistered = new(DateTimeOffset.UnixEpoch.AddMinutes(1));
        TestEntity sut = CreateEntityWith(registered);

        // Act
        TryToAddEvent(sut.DomainEvents, unregistered);

        // Assert
        sut.DomainEvents.ShouldHaveSingleItem().ShouldBe(registered);
    }

    private static TestEntity CreateEntityWith(TestDomainEvent domainEvent)
    {
        TestEntity entity = new();
        entity.Register(domainEvent);
        return entity;
    }

    private static void TryToAddEvent(IReadOnlyCollection<IDomainEvent> events, IDomainEvent domainEvent)
    {
        if (events is ICollection<IDomainEvent> { IsReadOnly: false } writableEvents)
        {
            writableEvents.Add(domainEvent);
        }
    }

    private sealed class TestEntity : EntityBase
    {
        public void Register(TestDomainEvent domainEvent) => RegisterDomainEvent(domainEvent);
    }

    private sealed class TestDomainEvent(DateTimeOffset occurredAt) : DomainEventBase(occurredAt)
    {
    }
}
