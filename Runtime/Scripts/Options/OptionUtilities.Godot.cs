#if GODOT
using Godot;

namespace SafedGames.UnionTypes.Options
{
    public static partial class OptionUtilities
    {
        public static Option<Node> GetNode(this Node baseNode, string path)
        {
            var node = baseNode.GetNode(path);
            return node is null ? None<Node>.Object : Some<Node>.Of(node);
        }

        public static Option<T> GetNode<T>(this Node baseNode, string path) where T : Node
        {
            var node = baseNode.GetNode<T>(path);
            return node is null ? None<T>.Object : Some<T>.Of(node);
        }

        public static Option<Node> GetNodeInTree(this Node baseNode, string path)
        {
            var node = baseNode.GetTree().GetRoot().GetNode(path);
            return node is null ? None<Node>.Object : Some<Node>.Of(node);
        }

        public static Option<T> GetNodeInTree<T>(this Node baseNode, string path) where T : Node
        {
            var node = baseNode.GetTree().GetRoot().GetNode<T>(path);
            return node is null ? None<T>.Object : Some<T>.Of(node);
        }
    }
}
#endif
