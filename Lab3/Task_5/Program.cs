using System;

public class Program
{
    public static void Main(string[] args)
    {
        

        var ul = new LightElementNode("ul", DisplayType.Block, TagType.Paired);
        ul.AddCssClass("main-list");

        var li1 = new LightElementNode("li", DisplayType.Block, TagType.Paired);
        li1.AddChild(new LightTextNode("Item 1"));

        var li2 = new LightElementNode("li", DisplayType.Block, TagType.Paired);
        li2.AddChild(new LightTextNode("Item 2"));

        var li3 = new LightElementNode("li", DisplayType.Block, TagType.Paired);
        li3.AddChild(new LightTextNode("Item 3"));

        ul.AddChild(li1);
        ul.AddChild(li2);
        ul.AddChild(li3);

        Console.WriteLine(ul.OuterHTML);
    }
}
