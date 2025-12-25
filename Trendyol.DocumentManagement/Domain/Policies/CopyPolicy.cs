
namespace Trendyol.DocumentManagement.Domain.Policies
{
    public sealed class CopyPolicy : IPolicy
    {
        public int Id => PolicyIds.Copy;
        public bool CanBeRemoved => true;
    }
}
