using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public class EntityEventsTests
{
    [Fact]
    public void EventsAnEntityRaisesAreListedInTheOrderItRaisedThem()
    {
        SampleEntity sut = new();
        SampleEvent first = AnEvent();
        SampleEvent second = AnEvent();

        sut.Raise(first, second);

        sut.DomainEvents.ShouldBe([first, second]);
    }

    [Fact]
    public void AnEntityListsNoEventsOnceItsEventsAreCleared()
    {
        SampleEntity sut = new();
        sut.Raise(AnEvent(), AnEvent());

        sut.ClearDomainEvents();

        sut.DomainEvents.ShouldBeEmpty();
    }

    private static SampleEvent AnEvent() => new(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
}
