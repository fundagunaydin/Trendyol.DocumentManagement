using Trendyol.DocumentManagement.Domain.Exceptions;

namespace Trendyol.DocumentManagement.Domain.ValueObjects
{
    public sealed class DirectoryName : IEquatable<DirectoryName>
    {
        public string Value { get; }

        public DirectoryName(string directoryValue)
        {
            directoryValue ??= "";
            directoryValue = directoryValue.Trim();

            if (string.IsNullOrWhiteSpace(directoryValue))
                throw new DomainException("Directory name cannot be empty.");

            if (directoryValue.Length > 20)
                throw new DomainException("Directory name cannot exceed 20 characters.");

            if (!directoryValue.All(char.IsLetterOrDigit))
                throw new DomainException("Directory name must be alphanumeric.");

            Value = directoryValue;
        }

        public bool Equals(DirectoryName? other) => other is not null && Value == other.Value;

        public override bool Equals(object? obj) => obj is DirectoryName other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public static bool operator ==(DirectoryName? left, DirectoryName? right) =>
            left is null ? right is null : left.Equals(right);

        public static bool operator !=(DirectoryName? left, DirectoryName? right) => !(left == right);

        public override string ToString() => Value;
    }
}
