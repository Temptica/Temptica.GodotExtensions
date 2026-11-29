using Godot;

namespace Temptica.GodotExtensions;

public static class NodeExtensions
{
    /// <summary>
    /// Gets all children (and recursive children if enabled) of a given type under this node.
    /// </summary>
    /// <param name="node"></param>
    /// <param name="recursive"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static List<T> GetAllChildren<T>(this Node? node, bool recursive = true) where T : GodotObject
    {
        if(node == null) return [];
        var children = node.GetChildren().ToList();
        var childrenOfT = children.OfType<T>().ToList();

        if (!recursive) return childrenOfT;
        
        foreach (var childNode in children)
        {
            childrenOfT.AddRange(childNode.GetAllChildren<T>(recursive));
        }
        return childrenOfT;
    }
    
    public static bool HasChild(this Node node, Node child) => node.GetChildren().Any(n => n == child);
    public static void RemoveChildIfExists(this Node node, Node child)
    {
        if (!node.HasChild(child)) return;
        node.RemoveChild(child);
    }
}