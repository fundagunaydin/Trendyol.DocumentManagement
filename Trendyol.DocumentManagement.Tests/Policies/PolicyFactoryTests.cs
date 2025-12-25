using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Policies;

namespace Trendyol.DocumentManagement.Tests.Policies;

public class PolicyFactoryTests
{
    [Fact]
    public void Create_WithTimeBasedId_ReturnsTimeBasedPolicy()
    {
        // Arrange
        var clock = new FakeClock { Now = DateTime.Now };

        // Act
        var policy = PolicyFactory.Create(PolicyIds.TimeBased, clock);

        // Assert
        Assert.IsType<TimeBasedPolicy>(policy);
        Assert.Equal(PolicyIds.TimeBased, policy.Id);
    }

    [Fact]
    public void Create_WithUndeletableId_ReturnsUndeletablePolicy()
    {
        // Arrange
        var clock = new FakeClock { Now = DateTime.Now };

        // Act
        var policy = PolicyFactory.Create(PolicyIds.Undeletable, clock);

        // Assert
        Assert.IsType<UndeletablePolicy>(policy);
        Assert.Equal(PolicyIds.Undeletable, policy.Id);
    }

    [Fact]
    public void Create_WithCopyId_ReturnsCopyPolicy()
    {
        // Arrange
        var clock = new FakeClock { Now = DateTime.Now };

        // Act
        var policy = PolicyFactory.Create(PolicyIds.Copy, clock);

        // Assert
        Assert.IsType<CopyPolicy>(policy);
        Assert.Equal(PolicyIds.Copy, policy.Id);
    }

    [Fact]
    public void Create_WithUnknownId_ThrowsDomainException()
    {
        // Arrange
        var clock = new FakeClock { Now = DateTime.Now };

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => PolicyFactory.Create(999, clock));
        Assert.Contains("Unknown policy id", ex.Message);
    }

}
