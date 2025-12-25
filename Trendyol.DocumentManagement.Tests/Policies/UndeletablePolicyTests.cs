using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Policies;

namespace Trendyol.DocumentManagement.Tests.Policies;

public class UndeletablePolicyTests
{
    [Fact]
    public void ValidateOperation_WithDeleteOperation_ThrowsDomainException()
    {
        var policy = new UndeletablePolicy();

        var ex = Assert.Throws<DomainException>(() => policy.ValidateOperation("delete"));
        Assert.Contains("cannot be deleted", ex.Message);
    }

    [Fact]
    public void ValidateOperation_WithOtherOperations_Succeeds()
    {
        var policy = new UndeletablePolicy();

        // Act & Assert - should not throw for non-delete operations
        policy.ValidateOperation("get-content");
        policy.ValidateOperation("set-content");
        policy.ValidateOperation("move");
        policy.ValidateOperation("approve");
    }

    [Fact]
    public void Id_Returns222()
    {
        var policy = new UndeletablePolicy();

        Assert.Equal(PolicyIds.Undeletable, policy.Id);
    }

    [Fact]
    public void CanBeRemoved_ReturnsTrue()
    {
        var policy = new UndeletablePolicy();

        Assert.True(policy.CanBeRemoved);
    }
}
