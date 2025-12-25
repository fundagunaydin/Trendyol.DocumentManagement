using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Nodes;
using Trendyol.DocumentManagement.Domain.ValueObjects;
using Directory = Trendyol.DocumentManagement.Domain.Nodes.Directory;

namespace Trendyol.DocumentManagement.Tests.Domain;

public class DirectoryTests
{
    [Fact]
    public void Constructor_CreatesEmptyDirectory()
    {
        // Arrange & Act
        var directory = new Directory(1, new DirectoryName("Documents"));

        // Assert
        Assert.Equal(1, directory.Id);
        Assert.Equal("Documents", directory.Name.Value);
        Assert.Empty(directory.Children);
    }

    [Fact]
    public void AddDirectoryChild_WithValidNode_AddsChild()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        var child = new Directory(2, new DirectoryName("Child"));

        // Act
        parent.AddDirectoryChild(child);

        // Assert
        Assert.Single(parent.Children);
        Assert.Contains(child, parent.Children);
    }

    [Fact]
    public void AddDirectoryChild_WithDuplicateId_ThrowsDomainException()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        var child1 = new Directory(2, new DirectoryName("Child1"));
        var child2 = new Directory(2, new DirectoryName("Child2"));
        parent.AddDirectoryChild(child1);

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => parent.AddDirectoryChild(child2));
        Assert.Contains("already used", ex.Message);
    }

    [Fact]
    public void AddDirectoryChild_ExceedingMaxChildren_ThrowsDomainException()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        for (int i = 2; i <= 11; i++)
        {
            parent.AddDirectoryChild(new Directory(i, new DirectoryName($"Child{i}")));
        }

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() =>
            parent.AddDirectoryChild(new Directory(12, new DirectoryName("OverLimit"))));
        Assert.Contains("cannot contain more than 10 nodes", ex.Message);
    }

    [Fact]
    public void RemoveDirectoryChild_RemovesChild()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        var child = new Directory(2, new DirectoryName("Child"));
        parent.AddDirectoryChild(child);

        // Act
        parent.RemoveDirectoryChild(child);

        // Assert
        Assert.Empty(parent.Children);
    }

    [Fact]
    public void FindDirectoryChildByName_FindsDirectory()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        var child = new Directory(2, new DirectoryName("Child"));
        parent.AddDirectoryChild(child);

        // Act
        var found = parent.FindDirectoryChildByName("Child");

        // Assert
        Assert.NotNull(found);
        Assert.Equal(child, found);
    }

    [Fact]
    public void FindDirectoryChildByName_FindsDocument()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));
        var doc = new Document(2, new DocumentName("file.txt"));
        parent.AddDirectoryChild(doc);

        // Act
        var found = parent.FindDirectoryChildByName("file.txt");

        // Assert
        Assert.NotNull(found);
        Assert.Equal(doc, found);
    }

    [Fact]
    public void FindDirectoryChildByName_ReturnsNullForNonExistent()
    {
        // Arrange
        var parent = new Directory(1, new DirectoryName("Parent"));

        // Act
        var found = parent.FindDirectoryChildByName("NonExistent");

        // Assert
        Assert.Null(found);
    }
}
