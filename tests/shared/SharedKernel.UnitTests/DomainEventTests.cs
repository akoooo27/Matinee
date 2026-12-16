using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public class DomainEventTests
{
    [Fact]
    public void AnEventCarriesExactlyTheOccurrenceTimeItWasGiven()
    {
        SampleEvent sut = new(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));

        sut.OccurredAt.ShouldBe(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
    }
}
