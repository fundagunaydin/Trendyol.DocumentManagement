
namespace Trendyol.DocumentManagement.Application.Dtos.Command
{
    public sealed class CreatePayloadDto
    {
        public string Path { get; set; } = "/";
        public CreateMetadata Metadata { get; set; } = new();
    }

    public sealed class CreateMetadata
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = ""; 
        public List<int> Policies { get; set; } = new();
    }
}
