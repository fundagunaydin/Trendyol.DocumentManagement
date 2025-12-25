using Trendyol.DocumentManagement.Domain.Exceptions;

namespace Trendyol.DocumentManagement.Domain.ValueObjects
{
    public sealed class DocumentName : IEquatable<DocumentName>
    {
        public string Value { get; }

        public DocumentName(string documentValue)
        {
            documentValue ??= "";
            documentValue = documentValue.Trim();

            if (string.IsNullOrWhiteSpace(documentValue))
                throw new DomainException("Document name cannot be empty.");

            if (documentValue.Length > 23)
                throw new DomainException("Document name cannot exceed 23 characters.");

            foreach (var valueItem in documentValue)
            {
                if (!(char.IsLetterOrDigit(valueItem) || valueItem == ' ' || valueItem == '.'))
                    throw new DomainException("Document name contains invalid characters.");
            }

            Value = documentValue;
        }

        public bool Equals(DocumentName? other) => other is not null && Value == other.Value;

        public override bool Equals(object? obj) => obj is DocumentName other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(DocumentName? left, DocumentName? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(DocumentName? left, DocumentName? right) => !(left == right);

        public override string ToString() => Value;
    }
}
