using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        string[] bookLines = new[]
        {
            "The Little Prince",
            "Chapter 1",
            "  Once upon a time...",
            "There was a little prince who lived on a planet far away.",
            "Chapter 2",
            "  He loved sunsets...",
            "It took him a long time to understand grown-ups."
        };

        var factory = new LightElementFactory();

        var root = new LightElementNode("div", DisplayType.Block, TagType.Paired);

        foreach (var line in bookLines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string tag;
            if (line == bookLines[0]) tag = "h1";
            else if (line.Length < 20) tag = "h2";
            else if (char.IsWhiteSpace(line[0])) tag = "blockquote";
            else tag = "p";

            var sharedElement = factory.GetElement(tag, DisplayType.Block, TagType.Paired);
            var instance = sharedElement.CloneShallow();
            instance.AddChild(new LightTextNode(line.Trim()));

            root.AddChild(instance);
        }

        Console.WriteLine(root.OuterHTML);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var memory = Process.GetCurrentProcess().PrivateMemorySize64 / 1024;
        Console.WriteLine($"\nMemory used: {memory} KB");
        Console.WriteLine($"Flyweight objects used: {factory.Count}");
    }
}
