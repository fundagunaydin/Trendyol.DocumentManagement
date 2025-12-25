using Trendyol.DocumentManagement.Domain.Policies;
using Trendyol.DocumentManagement.Domain.Policies.Interfaces;

namespace Trendyol.DocumentManagement.Domain.Nodes
{
    public abstract class Node
    {
        private readonly List<IPolicy> _policies = new();
        public int Id { get; }

        protected Node(int id)
        {
            if (id < 0)
                throw new Exceptions.DomainException("Id must be non-negative.");
            Id = id;
        }

        public IReadOnlyCollection<IPolicy> Policies => _policies.AsReadOnly();
        public bool HasPolicy(int policyId)
        {
            foreach (var policy in _policies)
            {
                if (policy.Id == policyId)
                    return true;
            }

            return false;
        }

        public void AddPolicy(IPolicy policy)
        {
            if (_policies.Any(p => p.Id == policy.Id))
                throw new Exceptions.DomainException("Policy already exists on node.");

            _policies.Add(policy);
        }

        protected void ValidateNodePolicies(string operationName)
        {
            foreach (var policy in _policies.OfType<IOperationPolicy>())
                policy.ValidateOperation(operationName);
        }

        protected void ClearPolicies()
        {
            _policies.Clear();
        }
    }
}
