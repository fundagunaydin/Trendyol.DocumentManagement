using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.ValueObjects;

namespace Trendyol.DocumentManagement.Tests.ValueObjects;

public class DocumentNameTests
{
    [Fact]
    public void Constructor_WithValidName_CreatesInstance()
    {
        // Arrange & Act
        var name = new DocumentName("test.txt");

        // Assert
        Assert.Equal("test.txt", name.Value);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsDomainException()
    {
        // Arrange & Act & Assert
        var ex = Assert.Throws<DomainException>(() => new DocumentName(""));
        Assert.Equal("Document name cannot be empty.", ex.Message);
    }

    [Fact]
    public void Constructor_WithWhitespaceName_ThrowsDomainException()
    {
        // Arrange & Act & Assert
        var ex = Assert.Throws<DomainException>(() => new DocumentName("   "));
        Assert.Equal("Document name cannot be empty.", ex.Message);
    }

    [Fact]
    public void Constructor_WithNameExceeding23Chars_ThrowsDomainException()
    {
        // Arrange
        var longName = new string('a', 24);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => new DocumentName(longName));
        Assert.Equal("Document name cannot exceed 23 characters.", ex.Message);
    }

    [Fact]
    public void Constructor_WithExactly23Chars_Succeeds()
    {
        // Arrange
        var exactName = new string('a', 23);

        // Act
        var name = new DocumentName(exactName);

        // Assert
        Assert.Equal(exactName, name.Value);
    }

    [Fact]
    public void Constructor_WithInvalidCharacters_ThrowsDomainException()
    {
        // Arrange & Act & Assert
        var ex = Assert.Throws<DomainException>(() => new DocumentName("test@file.txt"));
        Assert.Equal("Document name contains invalid characters.", ex.Message);
    }

    [Fact]
    public void Constructor_WithPeriod_Succeeds()
    {
        // Arrange & Act
        var name = new DocumentName("file.txt");

        // Assert
        Assert.Equal("file.txt", name.Value);
    }

    [Fact]
    public void Constructor_TrimsWhitespace()
    {
        // Arrange & Act
        var name = new DocumentName("  test.txt  ");

        // Assert
        Assert.Equal("test.txt", name.Value);
    }

    [Fact]
    public void Equals_WithSameValue_ReturnsTrue()
    {
        // Arrange
        var name1 = new DocumentName("test.txt");
        var name2 = new DocumentName("test.txt");

        // Act & Assert
        Assert.True(name1.Equals(name2));
        Assert.True(name1 == name2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ReturnsFalse()
    {
        // Arrange
        var name1 = new DocumentName("test1.txt");
        var name2 = new DocumentName("test2.txt");

        // Act & Assert
        Assert.False(name1.Equals(name2));
        Assert.True(name1 != name2);
    }
}
