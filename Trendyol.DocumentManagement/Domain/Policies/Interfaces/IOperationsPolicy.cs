namespace Trendyol.DocumentManagement.Domain.Policies.Interfaces
{
    public interface IOperationPolicy : IPolicy
    {
        void ValidateOperation(string operationName);
    }
}
