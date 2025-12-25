
namespace Trendyol.DocumentManagement.Domain.Policies
{
    public interface IPolicy
    {
        int Id { get; }
        bool CanBeRemoved { get; }
    }
}
