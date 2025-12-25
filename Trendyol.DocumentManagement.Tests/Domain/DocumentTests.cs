using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Nodes;
using Trendyol.DocumentManagement.Domain.ValueObjects;

namespace Trendyol.DocumentManagement.Tests.Domain;

public class DocumentTests
{
    [Fact]
    public void Constructor_CreatesDocumentInDraftStatus()
    {
        // Arrange & Act
        var doc = new Document(1, new DocumentName("test.txt"));

        // Assert
        Assert.Equal(DocumentStatusEnum.Draft, doc.Status);
        Assert.Equal(1, doc.Id);
        Assert.Equal("test.txt", doc.Name.Value);
    }

    [Fact]
    public void SetDocumentContent_InDraftStatus_Succeeds()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));

        // Act
        doc.SetDocumentContent("Hello World");

        // Assert
        Assert.Equal("Hello World", doc.GetDocumentContent());
    }

    [Fact]
    public void SetDocumentContent_InReviewStatus_ThrowsDomainException()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => doc.SetDocumentContent("New content"));
        Assert.Equal("Cannot edit content in REVIEW status.", ex.Message);
    }

    [Fact]
    public void SetDocumentContent_InPublishedStatus_ThrowsDomainException()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 
        doc.ApproveDocument(); 

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => doc.SetDocumentContent("New content"));
        Assert.Contains("Cannot edit content in PUBLISHED status", ex.Message);
    }

    [Fact]
    public void ApproveDocument_FromDraft_MovesToReview()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));

        // Act
        doc.ApproveDocument();

        // Assert
        Assert.Equal(DocumentStatusEnum.Review, doc.Status);
    }

    [Fact]
    public void ApproveDocument_FromReview_MovesToPublished()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 

        // Act
        doc.ApproveDocument();

        // Assert
        Assert.Equal(DocumentStatusEnum.Published, doc.Status);
    }

    [Fact]
    public void ApproveDocument_FromPublished_ThrowsDomainException()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 
        doc.ApproveDocument(); 

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => doc.ApproveDocument());
        Assert.Equal("Cannot approve a published document.", ex.Message);
    }

    [Fact]
    public void RejectDocument_FromReview_MovesToDraft()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 

        // Act
        doc.RejectDocument();

        // Assert
        Assert.Equal(DocumentStatusEnum.Draft, doc.Status);
    }

    [Fact]
    public void RejectDocument_FromDraft_ThrowsDomainException()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => doc.RejectDocument());
        Assert.Equal("Only REVIEW can be rejected.", ex.Message);
    }

    [Fact]
    public void MakeDraftDocument_FromPublished_MovesToDraft()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 
        doc.ApproveDocument(); 

        // Act
        doc.MakeDraftDocument();

        // Assert
        Assert.Equal(DocumentStatusEnum.Draft, doc.Status);
    }

    [Fact]
    public void MakeDraftDocument_FromPublished_ClearsPolicies()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));
        doc.ApproveDocument(); 
        doc.ApproveDocument(); 

        // Act
        doc.MakeDraftDocument();

        // Assert
        Assert.Empty(doc.Policies);
    }

    [Fact]
    public void MakeDraftDocument_FromDraft_ThrowsDomainException()
    {
        // Arrange
        var doc = new Document(1, new DocumentName("test.txt"));

        // Act & Assert
        var ex = Assert.Throws<DomainException>(() => doc.MakeDraftDocument());
        Assert.Contains("Only PUBLISHED can be moved to DRAFT", ex.Message);
    }
}
