using System.Text;
using Trendyol.DocumentManagement.Domain.Exceptions;

namespace Trendyol.DocumentManagement.Domain.ValueObjects
{
    public sealed class DocumentContent : IEquatable<DocumentContent>
    {
        public string Value { get; }

        public DocumentContent(string value)
        {
            value ??= "";
            var bytes = Encoding.UTF8.GetByteCount(value);
            if (bytes > 2 * 1024 * 1024)
                throw new DomainException("Document content cannot exceed 2MB.");

            Value = value;
        }

        public bool Equals(DocumentContent? other) => other is not null && Value == other.Value;

        public override bool Equals(object? obj) => obj is DocumentContent other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(DocumentContent? left, DocumentContent? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(DocumentContent? left, DocumentContent? right) => !(left == right);

        public override string ToString() => Value.Length > 50 ? Value[..50] + "..." : Value;
    }
}
