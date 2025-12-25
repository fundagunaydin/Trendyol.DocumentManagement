using Trendyol.DocumentManagement.Application.Dtos;
using Trendyol.DocumentManagement.Domain.Nodes;
using Trendyol.DocumentManagement.Domain.Repositories;
using Trendyol.DocumentManagement.Domain.ValueObjects;
using Directory = Trendyol.DocumentManagement.Domain.Nodes.Directory;

namespace Trendyol.DocumentManagement.Infrastructure.Persistence
{
    public sealed class InMemoryNodeRepository : INodeRepository 
    {
        private readonly Dictionary<int, Node> _allNodesById = new();
        private readonly Directory _directoryRoot;

        public InMemoryNodeRepository()
        {
            _directoryRoot = new Directory(0, new DirectoryName("root"));
            _allNodesById[_directoryRoot.Id] = _directoryRoot;
        }

        public Directory GetNodeRoot()
        {
            return _directoryRoot;
        }

        public void Save(Node node)
        {
            _allNodesById[node.Id] = node;
        }

        public void Delete(Node node)
        {
            _allNodesById.Remove(node.Id);
        }

        public Node? GetNodeById(int id)
        {
            if (_allNodesById.TryGetValue(id, out var node))
            {
                return node;
            }

            return null;
        }

        public Directory? GetNodeDirectoryByPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path == "/")
                return _directoryRoot;

            var getSplitPath = SplitPath(path);
            var current = _directoryRoot;

            foreach (var part in getSplitPath)
            {
                var next = current.Children.OfType<Directory>()
                    .FirstOrDefault(x => x.Name.Value == part);

                if (next is null)
                    return null;

                current = next;
            }

            return current;
        }

        public NodeWithParentResultDto GetNodeWithParentByPath(string fullPath)
        {
            Directory? parentDirectory;

            if (string.IsNullOrWhiteSpace(fullPath) || fullPath == "/")
                return new NodeWithParentResultDto
                {
                    Parent = null,
                    Node = _directoryRoot
                };


            var pathSegments = SplitPath(fullPath);
            if (pathSegments.Length == 0)
                return new NodeWithParentResultDto
                {
                    Parent = null,
                    Node = null
                };

            var parentSegments = pathSegments.Take(pathSegments.Length - 1).ToArray();
            var targetNodeName = pathSegments.Last();
            if (parentSegments.Length == 0)
            {
                parentDirectory = _directoryRoot;
            }
            else
            {
                var parentPath = "/" + string.Join("/", parentSegments);
                parentDirectory = GetNodeDirectoryByPath(parentPath);
            }

            if (parentDirectory is null)
                return new NodeWithParentResultDto
                {
                    Parent = null,
                    Node = null
                };


            var targetNode = parentDirectory.FindDirectoryChildByName(targetNodeName);
            return new NodeWithParentResultDto
            {
                Parent = parentDirectory,
                Node = targetNode
            };
        }


        private static string[] SplitPath(string path) =>
            path.Trim()
                .Trim('/')
                .Split('/', StringSplitOptions.RemoveEmptyEntries);
    }
}
