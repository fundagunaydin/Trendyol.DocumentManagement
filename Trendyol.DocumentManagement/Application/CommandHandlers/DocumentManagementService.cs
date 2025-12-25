using System.Buffers.Text;
using System.Security.Cryptography;
using Trendyol.DocumentManagement.Application.Dtos;
using Trendyol.DocumentManagement.Application.Dtos.Command;
using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Nodes;
using Trendyol.DocumentManagement.Domain.Policies;
using Trendyol.DocumentManagement.Domain.Repositories;
using Trendyol.DocumentManagement.Domain.ValueObjects;
using Directory = Trendyol.DocumentManagement.Domain.Nodes.Directory;

namespace Trendyol.DocumentManagement.Application.CommandHandlers
{
    public sealed class DocumentManagementService
    {
        private readonly INodeRepository _nodeRepository;
        private readonly IClock _clock; //Zaman bazlı kurallar için kullanılan clock abstraction
        private int _idForCopyPolicy = 1000;

        private int GenerateNewId() => Interlocked.Increment(ref _idForCopyPolicy); //Thread-safe şekilde yeni ve benzersiz bir id

        public DocumentManagementService(INodeRepository nodeRepository, IClock clock)
        {
            _nodeRepository = nodeRepository;
            _clock = clock;
        }

        public ResultCommandDto List(ListPayloadDto payloadDto)
        {
            var getNodeDirectory = _nodeRepository.GetNodeDirectoryByPath(payloadDto.Path); 
            if (getNodeDirectory is null)
                return Fail($"List failed: Path '{payloadDto.Path}' not found.");

            var children = getNodeDirectory.Children.Select(ConvertNodeToNodeDto).ToList();
            return Ok(new { children });
        }

        public ResultCommandDto Create(CreatePayloadDto payloadDto)
        {
            try
            {
                var getNodeById = _nodeRepository.GetNodeById(payloadDto.Metadata.Id);
                if (getNodeById != null)
                    return Fail(
                        $"Create failed: Id {payloadDto.Metadata.Id} is already in use. Please choose a different id.");

                var getNodeParent = _nodeRepository.GetNodeDirectoryByPath(payloadDto.Path);
                if (getNodeParent is null)
                    return Fail($"Create failed: Path '{payloadDto.Path}' not found.");

                var type = payloadDto.Metadata.Type?.ToUpperInvariant();

                Node node = type switch
                {
                    "DIRECTORY" => new Directory(payloadDto.Metadata.Id, new DirectoryName(payloadDto.Metadata.Name)),
                    "FILE" => new Document(payloadDto.Metadata.Id, new DocumentName(payloadDto.Metadata.Name)),
                    _ => throw new DomainException("Invalid node type.")
                };

                var policies = payloadDto.Metadata.Policies ?? new List<int>();
                foreach (var policy in policies)
                {
                    ValidateDocumentPolicyTarget(policy, node);
                    node.AddPolicy(PolicyFactory.Create(policy, _clock));
                }

                var isRoot = ReferenceEquals(getNodeParent, _nodeRepository.GetNodeRoot());
                if (isRoot && node is Document)
                    return Fail("Cannot create a file under the root directory");

                getNodeParent.AddDirectoryChild(node);
                _nodeRepository.Save(getNodeParent);
                _nodeRepository.Save(node);

                var createdPath = payloadDto.Path == "/"
                    ? $"/{payloadDto.Metadata.Name}"
                    : $"{payloadDto.Path.TrimEnd('/')}/{payloadDto.Metadata.Name}";

                return Ok($"Created at '{createdPath}'.");
            }
            catch (DomainException ex)
            {
                return Fail($"Create failed: {ex.Message}");
            }
        }

        public ResultCommandDto SetContent(SetContentPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is not Document document)
                    return Fail($"SetContent failed: Document with Id {payloadDto.DocumentId} not found.");

                document.SetDocumentContent(payloadDto.Content);
                _nodeRepository.Save(document);

                return Ok($"File '{document.Name.Value}' (Id: {document.Id}) content updated.");
            }
            catch (DomainException ex)
            {
                return Fail($"SetContent failed: {ex.Message}");
            }
        }

        public ResultCommandDto GetContent(GetContentPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is not Document document)
                    return Fail("Document not found.");

                var content = document.GetDocumentContent(); //Domain kuralı varsa burada tetiklenir(ör: time - based policy)
                return Ok(new { content });
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto SetPolicy(SetPolicyPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is null)
                    return Fail("Node not found.");

                if (node is Document document && document.Status == DocumentStatusEnum.Review)
                    return Fail("Cannot set policy on a REVIEW document.");


                ValidateDocumentPolicyTarget(payloadDto.PolicyId, node);
                node.AddPolicy(PolicyFactory.Create(payloadDto.PolicyId, _clock));


                _nodeRepository.Save(node);
                return Ok($"Policy {payloadDto.PolicyId} set.Id: {node.Id}.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto Delete(DeletePayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is null)
                    return Fail("Node not found.");

                var parent = FindNodeParent(_nodeRepository.GetNodeRoot(), node.Id);   // Parent directory recursive olarak bul
                if (parent is null && node is not Directory) 
                    return Fail("Parent not found.");

                if (node is Document document && document.Status == DocumentStatusEnum.Review)
                    return Fail("Cannot delete a REVIEW document.");

                if (HasUndeletableInSubtree(node))
                    return Fail("Cannot delete. Undeletable policy exists in subtree.");

                if (node is Document doc)
                    doc.GetDocumentContent(); // Validates time-based policy if set

                if (node is Directory dirNode)
                    DeleteDirectoryRecursive(dirNode);

                if (parent is not null)
                    parent.RemoveDirectoryChild(node);

                _nodeRepository.Delete(node);
                _nodeRepository.Save(parent ?? _nodeRepository.GetNodeRoot());

                return Ok($"Id: {node.Id} deleted.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto Move(MovePayloadDto payloadDto)
        {
            try
            {
                var nodeWithParentResult = _nodeRepository.GetNodeWithParentByPath(payloadDto.From);
                var fromParent = nodeWithParentResult.Parent;
                var node = nodeWithParentResult.Node;

                if (fromParent is null || node is null)
                    return Fail("Source not found.");

                var toDirectory = _nodeRepository.GetNodeDirectoryByPath(payloadDto.To);
                if (toDirectory is null)
                    return Fail("Target path not found.");

                var nodeRoot = _nodeRepository.GetNodeRoot();
                var targetIsRoot = ReferenceEquals(toDirectory, nodeRoot);

                if (node is Document doc && doc.Status == DocumentStatusEnum.Review)
                    return Fail("Cannot move a REVIEW document.");

                if (targetIsRoot && node is Document document && document.Status == DocumentStatusEnum.Draft)
                    return Fail("Cannot move a DRAFT document to root.");

                if (node is Document documentNode && documentNode.HasPolicy(PolicyIds.Copy))
                {
                    var copyId = GenerateNewId();
                    var copyDocument = new Document(copyId, new DocumentName(documentNode.Name.Value));

                    copyDocument.SetDocumentContent(documentNode.GetDocumentContent());

                    toDirectory.AddDirectoryChild(copyDocument);
                    _nodeRepository.Save(copyDocument);
                    _nodeRepository.Save(toDirectory);

                    return Ok($"Id: {node.Id} moved from '{payloadDto.From}' to '{payloadDto.To}'.");
                }

                fromParent.RemoveDirectoryChild(node);
                toDirectory.AddDirectoryChild(node);

                _nodeRepository.Save(fromParent);
                _nodeRepository.Save(toDirectory);

                return Ok($"Id: {node.Id} moved from '{payloadDto.From}' to '{payloadDto.To}'.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto Approve(StatusPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is not Document document)
                    return Fail("Document not found.");

                document.ApproveDocument();
                _nodeRepository.Save(document);

                return Ok($"File '{document.Name.Value}' (Id: {document.Id}) approved.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto Reject(StatusPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is not Document document)
                    return Fail("Document not found.");

                document.RejectDocument();
                _nodeRepository.Save(document);

                return Ok($"File '{document.Name.Value}' (Id: {document.Id}) rejected.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        public ResultCommandDto MakeDraft(StatusPayloadDto payloadDto)
        {
            try
            {
                var node = _nodeRepository.GetNodeById(payloadDto.DocumentId);
                if (node is not Document document)
                    return Fail("Document not found.");

                document.MakeDraftDocument();
                _nodeRepository.Save(document);

                return Ok($"File '{document.Name.Value}' (Id: {document.Id}) moved to DRAFT.");
            }
            catch (DomainException ex)
            {
                return Fail(ex.Message);
            }
        }

        private static void ValidateDocumentPolicyTarget(int policyId, Node node)
        {
            if (policyId == PolicyIds.TimeBased && node is not Document)
                throw new DomainException("Time-based policy can be set only on documents.");

            if (policyId == PolicyIds.Copy && node is not Document)
                throw new DomainException("Copy policy can be set only on documents.");
        }

        private static bool HasUndeletableInSubtree(Node node)
        {
            if (node.HasPolicy(PolicyIds.Undeletable))
                return true;

            if (node is Directory directory)
                return directory.Children.Any(HasUndeletableInSubtree);

            return false;
        }

        private void DeleteDirectoryRecursive(Directory directory)
        {
            var children = directory.Children.ToList();
            foreach (var child in children)
            {
                if (child is Directory subDirectory)
                    DeleteDirectoryRecursive(subDirectory);

                _nodeRepository.Delete(child);
                directory.RemoveDirectoryChild(child);
            }
            _nodeRepository.Delete(directory);
        }
        private NodeDto ConvertNodeToNodeDto(Node node)
        {
            if (node is Directory directory)
            {
                return new NodeDto
                {
                    Id = directory.Id,
                    Name = directory.Name.Value,
                    Type = "DIRECTORY",
                    Policies = directory.Policies.Select(p => p.Id).ToList(),
                    Children = directory.Children.Select(ConvertNodeToNodeDto).ToList(),
                    Status = null
                };
            }

            if (node is Document document)
            {
                return new NodeDto
                {
                    Id = document.Id,
                    Name = document.Name.Value,
                    Type = "FILE",
                    Status = document.Status.ToString(),
                    Policies = document.Policies.Select(p => p.Id).ToList(),
                    Children = null
                };
            }

            throw new InvalidOperationException("Unknown node type.");

        }

        private static Directory? FindNodeParent(Directory current, int childId)
        {
            foreach (var child in current.Children)
            {
                if (child.Id == childId)
                    return current;

                if (child is Directory subDir)
                {
                    var foundParent = FindNodeParent(subDir, childId);
                    if (foundParent is not null)
                        return foundParent;
                }
            }

            return null;
        }

        private static ResultCommandDto Ok(object message) => new() { Result = true, Message = message };

        private static ResultCommandDto Fail(string message) => new() { Result = false, Message = message };

    }
}
