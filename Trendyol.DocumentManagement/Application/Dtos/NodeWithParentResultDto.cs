using Trendyol.DocumentManagement.Domain.Nodes;
using Directory = Trendyol.DocumentManagement.Domain.Nodes.Directory;

namespace Trendyol.DocumentManagement.Application.Dtos
{
    public sealed class NodeWithParentResultDto
    {
        public Directory? Parent { get; init; }
        public Node? Node { get; init; }
    }
}
