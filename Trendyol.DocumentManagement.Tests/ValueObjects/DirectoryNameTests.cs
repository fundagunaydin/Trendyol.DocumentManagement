using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.ValueObjects;

namespace Trendyol.DocumentManagement.Tests.ValueObjects;

public class DirectoryNameTests
{
    [Fact]
    public void Constructor_WithValidName_CreatesInstance()
    {
        var name = new DirectoryName("Documents");

        Assert.Equal("Documents", name.Value);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsDomainException()
    {
        // Arrange & Act & Assert
        var ex = Assert.Throws<DomainException>(() => new DirectoryName(""));
        Assert.Equal("Directory name cannot be empty.", ex.Message);
    }

    [Fact]
    public void Constructor_WithNameExceeding20Chars_ThrowsDomainException()
    {
        var longName = new string('a', 21);

        var ex = Assert.Throws<DomainException>(() => new DirectoryName(longName));
        Assert.Equal("Directory name cannot exceed 20 characters.", ex.Message);
    }

    [Fact]
    public void Constructor_WithExactly20Chars_Succeeds()
    {
        var exactName = new string('a', 20);

        var name = new DirectoryName(exactName);

        Assert.Equal(exactName, name.Value);
    }

    [Fact]
    public void Constructor_WithNonAlphanumericChars_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new DirectoryName("test-folder"));
        Assert.Equal("Directory name must be alphanumeric.", ex.Message);
    }

    [Fact]
    public void Constructor_WithSpaces_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new DirectoryName("my folder"));
        Assert.Equal("Directory name must be alphanumeric.", ex.Message);
    }

    [Fact]
    public void Constructor_WithNumbers_Succeeds()
    {
        var name = new DirectoryName("Folder123");

        Assert.Equal("Folder123", name.Value);
    }

    [Fact]
    public void Equals_WithSameValue_ReturnsTrue()
    {
        var name1 = new DirectoryName("Documents");
        var name2 = new DirectoryName("Documents");

        Assert.True(name1.Equals(name2));
        Assert.True(name1 == name2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ReturnsFalse()
    {
        var name1 = new DirectoryName("Documents");
        var name2 = new DirectoryName("Files");

        Assert.False(name1.Equals(name2));
        Assert.True(name1 != name2);
    }
}
