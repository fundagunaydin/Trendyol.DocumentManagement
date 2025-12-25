using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Enums;
using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.Policies.Interfaces;

namespace Trendyol.DocumentManagement.Domain.Policies
{
    public sealed class TimeBasedPolicy : IOperationPolicy
    {
        private readonly IClock _clock;

        public TimeBasedPolicy(IClock clock)
        {
            _clock = clock;
        }

        public int Id => PolicyIds.TimeBased;
        public bool CanBeRemoved => false;

        public void ValidateOperation(string operationName)
        {
            if (string.Equals(operationName, "list", StringComparison.OrdinalIgnoreCase))
                return;

            var hour = _clock.Now.Hour;

            // Business hours: 09:00 - 18:00
            if (hour < 9 || hour >= 18)
                throw new DomainException("Operation not allowed outside business hours.");
        }
    }
}
