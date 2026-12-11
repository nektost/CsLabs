using System;
using System.Collections.Generic;
using System.IO;

internal class Program
{
    private static void Main()
    {
        string[] lines = File.ReadAllLines("tree.txt");
        TreeItem root = TreeBuilder.Build(lines);

        Console.WriteLine(root.Name);
        PrintTree(root);

        Console.ReadLine();
    }

    private static void PrintTree(TreeItem item)
    {
        for (int i = 0; i < item.Children.Count; i++)
        {
            var child = item.Children[i];
            int depth = 0;
            var parent = item;

            while (parent != null)
            {
                depth++;
                parent = parent.Parent;
            }

            for (int j = 0; j < depth; j++)
            {
                Console.Write("│ ");
            }

            Console.WriteLine("├─" + child.Name);
            PrintTree(child);
        }
    }
}

public class TreeItem
{
    public string Name { get; set; } = "";
    public TreeItem? Parent { get; set; }
    public List<TreeItem> Children { get; set; } = new List<TreeItem>();
}

public static class TreeBuilder
{
    public static TreeItem Build(string[] lines)
    {
        var root = new TreeItem { Name = lines[0] };
        var current = root;
        int i = 1;

        while (i < lines.Length)
        {
            string line = lines[i].Trim();

            if (line == "")
            {
                i++;
                continue;
            }

            if (line == "END")
            {
                if (current.Parent != null)
                {
                    current = current.Parent;
                }
                i++;
                continue;
            }

            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6);
                var newItem = new TreeItem { Name = name, Parent = current };
                current.Children.Add(newItem);
                current = newItem;
                i++;
                continue;
            }

            i++;
        }

        return root;
    }
}