using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public class EntityEventsTests
{
    [Fact]
    public void Events_an_entity_raises_are_listed_in_the_order_it_raised_them()
    {
        // Arrange
        SampleEntity sut = new();
        SampleEvent first = AnEvent();
        SampleEvent second = AnEvent();

        // Act
        sut.Raise(first, second);

        // Assert
        sut.DomainEvents.ShouldBe([first, second]);
    }

    [Fact]
    public void An_entity_lists_no_events_once_its_events_are_cleared()
    {
        // Arrange
        SampleEntity sut = new();
        sut.Raise(AnEvent(), AnEvent());

        // Act
        sut.ClearDomainEvents();

        // Assert
        sut.DomainEvents.ShouldBeEmpty();
    }

    private static SampleEvent AnEvent() => new(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
}
