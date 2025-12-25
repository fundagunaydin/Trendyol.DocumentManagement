
namespace Trendyol.DocumentManagement.Domain.Abstractions
{
    public sealed class FakeClock : IClock
    {
        public DateTime Now { get; set; }
    }
}
