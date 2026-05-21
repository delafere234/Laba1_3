using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Дерево с подсчётом количества узлов \n");

        var root = new Tree<string>("Корень");

        var child1 = new Tree<string>("Узел 1.1");
        var child2 = new Tree<string>("Узел 1.2");
        var child3 = new Tree<string>("Узел 1.3");

        root.AddChild(child1);
        root.AddChild(child2);
        root.AddChild(child3);

        var subChild1 = new Tree<string>("Узел 2.1 (под 1.1)");
        var subChild2 = new Tree<string>("Узел 2.2 (под 1.1)");
        child1.AddChild(subChild1);
        child1.AddChild(subChild2);

        var subChild3 = new Tree<string>("Узел 2.3 (под 1.2)");
        child2.AddChild(subChild3);

        var deepChild = new Tree<string>("Узел 3.1 (под 2.1)");
        subChild1.AddChild(deepChild);

        Console.WriteLine("Структура дерева (прямой рекурсивный обход):");
        root.TraverseDepthFirst();

        Console.WriteLine("\nПодсчёт количества узлов");
        Console.WriteLine($"Всего узлов во всём дереве (включая корень): {root.CountNodes()}");
        Console.WriteLine($"Всего узлов в поддереве узла \"Узел 1.1\": {child1.CountNodes()}");
        Console.WriteLine($"Всего узлов в поддереве узла \"Узел 1.2\": {child2.CountNodes()}");
        Console.WriteLine($"Всего узлов в поддереве узла \"Узел 2.1\": {subChild1.CountNodes()}");
        Console.WriteLine($"Всего узлов в поддереве узла \"Узел 3.1\" лист: {deepChild.CountNodes()}");

    }
}