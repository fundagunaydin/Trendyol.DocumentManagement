
namespace Trendyol.DocumentManagement.Application.Dtos
{
    public sealed class NodeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = ""; 
        public List<int> Policies { get; set; } = new();
        public List<NodeDto>? Children { get; set; }
        public string? Status { get; set; }
    }
}
