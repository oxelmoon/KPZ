using System.Net;
using System.Text;
using LightHTML.Core;

namespace LightHTML.Visitors;

/// <summary>Форматує документ з відступами (на відміну від однорядкового OuterHTML).</summary>
public class PrettyPrintVisitor : ILightNodeVisitor
{
    private readonly StringBuilder _sb = new();
    private readonly string _indentUnit;
    private int _level;

    public PrettyPrintVisitor(int indent = 2) => _indentUnit = new string(' ', indent);

    public string Result => _sb.ToString();

    private string Indent => string.Concat(Enumerable.Repeat(_indentUnit, _level));

    public void VisitElement(LightElementNode element)
    {
        if (element.TagType == TagType.Single)
        {
            _sb.AppendLine(Indent + element.StartTag);
            return;
        }

        // Короткий елемент з одним текстом — в один рядок.
        if (element.Children.Count == 1 && element.Children[0] is LightTextNode only && element.State.RenderChildren)
        {
            _sb.AppendLine($"{Indent}{element.StartTag}{WebUtility.HtmlEncode(only.Text)}{element.EndTag}");
            return;
        }

        _sb.AppendLine(Indent + element.StartTag);
        _level++;
        if (element.State.RenderChildren)
            foreach (var child in element.Children) child.Accept(this);
        else
            _sb.AppendLine(Indent + element.State.Placeholder);
        _level--;
        _sb.AppendLine(Indent + element.EndTag);
    }

    public void VisitText(LightTextNode text) =>
        _sb.AppendLine(Indent + WebUtility.HtmlEncode(text.Text));
}
