using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Policies;
using Trendyol.DocumentManagement.Domain.Policies.Interfaces;

namespace Trendyol.DocumentManagement.Tests.Policies;

public class TimeBasedPolicyTests
{
    [Fact]
    public void ValidateOperation_DuringBusinessHours_Succeeds()
    {
        // Arrange - 10:00 AM (business hours)
        var clock = new FakeClock { Now = new DateTime(2024, 1, 15, 10, 0, 0) };
        var policy = new TimeBasedPolicy(clock);

        // Act & Assert - should not throw
        policy.ValidateOperation("get-content");
    }

    [Fact]
    public void ValidateOperation_BeforeBusinessHours_ThrowsDomainException()
    {
        // Arrange - 8:00 AM (before business hours)
        var clock = new FakeClock { Now = new DateTime(2024, 1, 15, 8, 0, 0) };
        var policy = new TimeBasedPolicy(clock);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => policy.ValidateOperation("get-content"));
        Assert.Contains("outside business hours", ex.Message);
    }

    [Fact]
    public void ValidateOperation_AfterBusinessHours_ThrowsDomainException()
    {
        // Arrange - 18:00 (after business hours)
        var clock = new FakeClock { Now = new DateTime(2024, 1, 15, 18, 0, 0) };
        var policy = new TimeBasedPolicy(clock);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => policy.ValidateOperation("get-content"));
        Assert.Contains("outside business hours", ex.Message);
    }

    [Fact]
    public void ValidateOperation_AtStartOfBusinessHours_Succeeds()
    {
        // Arrange - 9:00 AM (start of business hours)
        var clock = new FakeClock { Now = new DateTime(2024, 1, 15, 9, 0, 0) };
        var policy = new TimeBasedPolicy(clock);

        // Act & Assert - should not throw
        policy.ValidateOperation("set-content");
    }

    [Fact]
    public void ValidateOperation_JustBeforeEndOfBusinessHours_Succeeds()
    {
        // Arrange - 17:59 (just before end of business hours)
        var clock = new FakeClock { Now = new DateTime(2024, 1, 15, 17, 59, 0) };
        var policy = new TimeBasedPolicy(clock);

        // Act & Assert - should not throw
        policy.ValidateOperation("approve");
    }

    [Fact]
    public void Id_Returns111()
    {
        var clock = new FakeClock { Now = DateTime.Now };
        var policy = new TimeBasedPolicy(clock);

        Assert.Equal(PolicyIds.TimeBased, policy.Id);
    }

    [Fact]
    public void CanBeRemoved_ReturnsFalse()
    {
        var clock = new FakeClock { Now = DateTime.Now };
        var policy = new TimeBasedPolicy(clock);

        Assert.False(policy.CanBeRemoved);
    }
}
