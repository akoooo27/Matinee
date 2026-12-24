using Shouldly;

using Xunit;

namespace SharedKernel.UnitTests;

public sealed class DomainEventBaseTests
{
    [Fact]
    public void A_domain_event_preserves_its_occurrence_time()
    {
        // Arrange
        DateTimeOffset occurredAt = new(
            year: 2026,
            month: 4,
            day: 15,
            hour: 19,
            minute: 30,
            second: 12,
            millisecond: 345,
            offset: TimeSpan.FromHours(4));

        // Act
        TestDomainEvent sut = new(occurredAt);

        // Assert
        sut.OccurredAt.ShouldBe(occurredAt);
    }

    private sealed class TestDomainEvent(DateTimeOffset occurredAt) : DomainEventBase(occurredAt)
    {
    }
}
