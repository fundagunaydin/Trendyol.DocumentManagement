
namespace Trendyol.DocumentManagement.Application.Dtos.Command
{
    public sealed class SetContentPayloadDto
    {
        public int DocumentId { get; set; }
        public string Content { get; set; } = "";
    }
}
