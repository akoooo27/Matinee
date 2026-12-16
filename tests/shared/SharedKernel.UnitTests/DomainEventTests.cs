using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public class DomainEventTests
{
    [Fact]
    public void An_event_carries_exactly_the_occurrence_time_it_was_given()
    {
        // Arrange
        DateTimeOffset occurredAt = new(2026, 3, 14, 18, 30, 0, TimeSpan.Zero);

        // Act
        SampleEvent sut = new(occurredAt);

        // Assert
        sut.OccurredAt.ShouldBe(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
    }
}
