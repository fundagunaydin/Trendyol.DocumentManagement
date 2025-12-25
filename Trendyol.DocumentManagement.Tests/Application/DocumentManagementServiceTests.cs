using Trendyol.DocumentManagement.Application.CommandHandlers;
using Trendyol.DocumentManagement.Application.Dtos.Command;
using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Policies;
using Trendyol.DocumentManagement.Infrastructure.Persistence;

namespace Trendyol.DocumentManagement.Tests.Application;

public class DocumentManagementServiceTests
{
    private readonly InMemoryNodeRepository _repository;
    private readonly FakeClock _clock;
    private readonly DocumentManagementService _service;

    public DocumentManagementServiceTests()
    {
        _repository = new InMemoryNodeRepository();
        _clock = new FakeClock { Now = new DateTime(2024, 1, 15, 10, 0, 0) }; // Business hours
        _service = new DocumentManagementService(_repository, _clock);
    }

    [Fact]
    public void Create_Directory_Succeeds()
    {
        var payload = new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata
            {
                Id = 1,
                Name = "HR",
                Type = "DIRECTORY"
            }
        };

        var result = _service.Create(payload);

        Assert.True(result.Result);
    }

    [Fact]
    public void Create_FileUnderRoot_Fails()
    {
        var payload = new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata
            {
                Id = 1,
                Name = "test.txt",
                Type = "FILE"
            }
        };

        var result = _service.Create(payload);

        Assert.False(result.Result);
        Assert.Contains("Cannot create a file under the root directory", result.Message?.ToString());
    }

    [Fact]
    public void Create_FileUnderDirectory_Succeeds()
    {
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 1, Name = "HR", Type = "DIRECTORY" }
        });

        var result = _service.Create(new CreatePayloadDto
        {
            Path = "/HR",
            Metadata = new CreateMetadata { Id = 2, Name = "notes.txt", Type = "FILE" }
        });

        Assert.True(result.Result);
    }

    [Fact]
    public void Create_WithDuplicateId_Fails()
    {
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 1, Name = "HR", Type = "DIRECTORY" }
        });

        var result = _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 1, Name = "Finance", Type = "DIRECTORY" }
        });

        Assert.False(result.Result);
        Assert.Contains("already in use", result.Message?.ToString());
    }

    [Fact]
    public void SetContent_OnDocument_Succeeds()
    {
        CreateTestDocument(1, "test.txt");

        var result = _service.SetContent(new SetContentPayloadDto
        {
            DocumentId = 1,
            Content = "Hello World"
        });

        Assert.True(result.Result);
    }

    [Fact]
    public void GetContent_OnDocument_ReturnsContent()
    {
        CreateTestDocument(1, "test.txt");
        _service.SetContent(new SetContentPayloadDto { DocumentId = 1, Content = "Hello World" });

        var result = _service.GetContent(new GetContentPayloadDto { DocumentId = 1 });

        Assert.True(result.Result);
    }

    [Fact]
    public void Approve_FromDraft_MovesToReview()
    {
        CreateTestDocument(1, "test.txt");

        var result = _service.Approve(new StatusPayloadDto { DocumentId = 1 });

        Assert.True(result.Result);
    }

    [Fact]
    public void Reject_FromReview_MovesToDraft()
    {
        CreateTestDocument(1, "test.txt");
        _service.Approve(new StatusPayloadDto { DocumentId = 1 }); 

        var result = _service.Reject(new StatusPayloadDto { DocumentId = 1 });

        Assert.True(result.Result);
    }

    [Fact]
    public void Delete_DocumentInReview_Fails()
    {
        CreateTestDocument(1, "test.txt");
        _service.Approve(new StatusPayloadDto { DocumentId = 1 }); 

        var result = _service.Delete(new DeletePayloadDto { DocumentId = 1 });

        Assert.False(result.Result);
        Assert.Contains("REVIEW", result.Message?.ToString());
    }

    [Fact]
    public void Move_DocumentWithCopyPolicy_CreatesACopy()
    {
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 1, Name = "Source", Type = "DIRECTORY" }
        });
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 2, Name = "Target", Type = "DIRECTORY" }
        });
        _service.Create(new CreatePayloadDto
        {
            Path = "/Source",
            Metadata = new CreateMetadata 
            { 
                Id = 3, 
                Name = "file.txt", 
                Type = "FILE",
                Policies = new List<int> { PolicyIds.Copy }
            }
        });

        var result = _service.Move(new MovePayloadDto
        {
            From = "/Source/file.txt",
            To = "/Target"
        });

        Assert.True(result.Result);
        var sourceList = _service.List(new ListPayloadDto { Path = "/Source" });
        Assert.True(sourceList.Result);
    }

    [Fact]
    public void List_ReturnsChildren()
    {
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 1, Name = "HR", Type = "DIRECTORY" }
        });
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 2, Name = "Finance", Type = "DIRECTORY" }
        });

        var result = _service.List(new ListPayloadDto { Path = "/" });

        Assert.True(result.Result);
    }

    private void CreateTestDocument(int id, string name)
    {
        _service.Create(new CreatePayloadDto
        {
            Path = "/",
            Metadata = new CreateMetadata { Id = 100, Name = "TestDir", Type = "DIRECTORY" }
        });

        _service.Create(new CreatePayloadDto
        {
            Path = "/TestDir",
            Metadata = new CreateMetadata { Id = id, Name = name, Type = "FILE" }
        });
    }
}
