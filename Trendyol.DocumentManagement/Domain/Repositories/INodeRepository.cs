using Trendyol.DocumentManagement.Application.Dtos;
using Trendyol.DocumentManagement.Domain.Nodes;
using Directory = Trendyol.DocumentManagement.Domain.Nodes.Directory;

namespace Trendyol.DocumentManagement.Domain.Repositories
{
    public interface INodeRepository
    {
        Node? GetNodeById(int id);
        Directory GetNodeRoot();
        Directory? GetNodeDirectoryByPath(string path);
        NodeWithParentResultDto GetNodeWithParentByPath(string fullPath);
        void Save(Node node);
        void Delete(Node node);
    }


}
