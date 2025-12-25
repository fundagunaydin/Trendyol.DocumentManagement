using Trendyol.DocumentManagement.Domain.Exceptions;
using Trendyol.DocumentManagement.Domain.ValueObjects;

namespace Trendyol.DocumentManagement.Domain.Nodes
{
    public sealed class Directory : Node
    {
        public const int MaxChildren = 10;

        private readonly List<Node> _directoryChildren = new();
        public DirectoryName Name { get; private set; }
        public IReadOnlyCollection<Node> Children => _directoryChildren.AsReadOnly();

        public Directory(int id, DirectoryName name) : base(id)
        {
            Name = name;
        }

        public void AddDirectoryChild(Node node)
        {
            ValidateNodePolicies("create");

            if (_directoryChildren.Any(c => c.Id == node.Id))
                throw new DomainException($"Id '{node.Id}' is already used under directory '{Name.Value}'.");

            if (_directoryChildren.Count >= MaxChildren)
                throw new DomainException("Directory cannot contain more than 10 nodes.");

            _directoryChildren.Add(node);
        }

        public void RemoveDirectoryChild(Node node)
        {
            ValidateNodePolicies("delete");
            _directoryChildren.Remove(node);
        }

        public Node? FindDirectoryChildByName(string name) =>
            _directoryChildren.FirstOrDefault(c =>
                c is Directory d && d.Name.Value == name ||
                c is Document f && f.Name.Value == name);
    }
}
