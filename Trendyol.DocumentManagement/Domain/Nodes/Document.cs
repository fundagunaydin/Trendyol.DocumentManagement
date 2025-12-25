using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Policies;
using Trendyol.DocumentManagement.Domain.ValueObjects;

namespace Trendyol.DocumentManagement.Domain.Nodes
{
    public sealed class Document : Node
    {
        public Document(int id, DocumentName name) : base(id)
        {
            Name = name;
            Status = DocumentStatusEnum.Draft;
        }

        public DocumentName Name { get; private set; }
        public DocumentStatusEnum Status { get; private set; }

        private DocumentContent? _content;

        public string GetDocumentContent()
        {
            ValidateNodePolicies("get-content");
            return _content?.Value ?? "";
        }

        public void SetDocumentContent(string content)
        {
            ValidateNodePolicies("set-content");

            if (Status == DocumentStatusEnum.Review)
                throw new Exceptions.DomainException("Cannot edit content in REVIEW status.");

            if (Status == DocumentStatusEnum.Published)
                throw new Exceptions.DomainException("Cannot edit content in PUBLISHED status. Use make-draft first.");

            _content = new DocumentContent(content);
        }

        public void ApproveDocument()
        {
            ValidateNodePolicies("approve");

            if (Status == DocumentStatusEnum.Draft)
            {
                Status = DocumentStatusEnum.Review;
                return;
            }

            if (Status == DocumentStatusEnum.Review)
            {
                Status = DocumentStatusEnum.Published;
                return;
            }

            throw new Exceptions.DomainException("Cannot approve a published document.");
        }

        public void RejectDocument()
        {
            ValidateNodePolicies("reject");

            if (Status != DocumentStatusEnum.Review)
                throw new Exceptions.DomainException("Only REVIEW can be rejected.");

            Status = DocumentStatusEnum.Draft;
        }

        public void MakeDraftDocument()
        {
            ValidateNodePolicies("make-draft");

            if (Status != DocumentStatusEnum.Published)
                throw new Exceptions.DomainException("Only PUBLISHED can be moved to DRAFT via make-draft.");

            Status = DocumentStatusEnum.Draft;
            ClearAllPolicies();
        }

        private void ClearAllPolicies()
        {
            ClearPolicies();
        }
    }
}
