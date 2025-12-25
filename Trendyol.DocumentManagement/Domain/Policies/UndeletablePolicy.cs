using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Policies.Interfaces;

namespace Trendyol.DocumentManagement.Domain.Policies
{
    public sealed class UndeletablePolicy : IOperationPolicy
    {
        public int Id => PolicyIds.Undeletable;
        public bool CanBeRemoved => true;
        public void ValidateOperation(string operationName)
        {
            if (string.Equals(operationName, "delete", StringComparison.OrdinalIgnoreCase))
                throw new DomainException("Node cannot be deleted due to undeletable policy.");
        }
    }
}
