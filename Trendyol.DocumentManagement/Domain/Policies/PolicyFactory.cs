using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Domain.Exceptions;

namespace Trendyol.DocumentManagement.Domain.Policies
{
    public static class PolicyFactory
    {
        public static IPolicy Create(int policyId, IClock clock) => policyId switch
        {
            PolicyIds.TimeBased => new TimeBasedPolicy(clock),
            PolicyIds.Undeletable => new UndeletablePolicy(),
            PolicyIds.Copy => new CopyPolicy(),
            _ => throw new DomainException($"Unknown policy id: {policyId}")
        };
    }
}
