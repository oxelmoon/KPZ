using System.Collections.Generic;
using System.Text;

public class LightElementNode : LightNode
{
    public string TagName { get; }
    public DisplayType Display { get; }
    public TagType TagType { get; }

    public List<string> CssClasses { get; } = new();
    public List<LightNode> Children { get; } = new();

    public LightElementNode(string tagName, DisplayType display, TagType tagType)
    {
        TagName = tagName;
        Display = display;
        TagType = tagType;
    }

    public void AddCssClass(string cssClass)
    {
        CssClasses.Add(cssClass);
    }

    public void AddChild(LightNode child)
    {
        Children.Add(child);
    }

    public override string InnerHTML
    {
        get
        {
            StringBuilder sb = new();
            foreach (var child in Children)
            {
                sb.Append(child.OuterHTML);
            }
            return sb.ToString();
        }
    }

    public override string OuterHTML
    {
        get
        {
            var classAttr = CssClasses.Count > 0 ? $" class=\"{string.Join(" ", CssClasses)}\"" : "";
            if (TagType == TagType.Single)
                return $"<{TagName}{classAttr}/>";
            else
                return $"<{TagName}{classAttr}>{InnerHTML}</{TagName}>";
        }
    }
}
