using System.Collections.Generic;

public class Tree<T>
{
    public T Value { get; }
    public List<Tree<T>> Children { get; }

    public Tree(T value)
    {
        Value = value;
        Children = new List<Tree<T>>();
    }

    public void AddChild(Tree<T> child)
    {
        Children.Add(child);
    }

    public int CountNodes()
    {
        int count = 1;
        foreach (var child in Children)
        {
            count += child.CountNodes();
        }
        return count;
    }

    public void TraverseDepthFirst(int level = 0)
    {
        string indent = new string(' ', level * 2);
        Console.WriteLine($"{indent}{Value}");
        foreach (var child in Children)
        {
            child.TraverseDepthFirst(level + 1);
        }
    }
}