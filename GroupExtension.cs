using Godot;
using Temptica.GodotExtensions.Models;

namespace Temptica.GodotExtensions;

public static class GroupExtension
{
    private const int Length = 5; //length of "Group"

    /// <summary>
    /// easier way to call group methods using statically typed strings
    /// </summary>
    /// <param name="tree"></param>
    /// <param name="methode"></param>
    /// <param name="variants"></param>
    /// <typeparam name="T"></typeparam>
    public static void CallGroup<T>(this SceneTree tree, StringName methode, params Variant[] variants) where T : IGroup
    {
        var groupName = typeof(T).Name[..^Length];
        tree.CallGroup(groupName, methode, variants);
    }

    extension(Node node)
    {
        public void CallGroup<T>(StringName methode, params Variant[] variants) where T : IGroup
        {
            node.GetTree().CallGroup<T>(methode, variants);
        }

        public void AddToGroup<T>() where T : IGroup
        {
            var groupName = typeof(T).Name[..^Length];
            node.AddToGroup(groupName);
        }

        public List<NodeType> GetNodesInGroup<NodeType, GroupType>() where NodeType : Node where GroupType : IGroup
        {
            var groupName = typeof(GroupType).Name[..^Length];
            return node.GetTree().GetNodesInGroup(groupName).OfType<NodeType>().ToList();
        }

        public int GetNodesCountInGroup<GroupType>() where GroupType : IGroup
        {
            var groupName =  typeof(GroupType).Name[..^Length];
            return node.GetTree().GetNodeCountInGroup(groupName);
        }
        
        public void RemoveFromGroup<T>() where T : IGroup
        {
            var groupName = typeof(T).Name[..^Length];
            node.RemoveFromGroup(groupName);
        }
    }
}