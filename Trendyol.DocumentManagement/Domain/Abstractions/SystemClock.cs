namespace Trendyol.DocumentManagement.Domain.Abstractions
{
    public sealed class SystemClock : IClock
    {
        public DateTime Now => DateTime.Now;
    }
}
