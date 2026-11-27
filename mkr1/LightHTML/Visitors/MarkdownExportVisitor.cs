using System.Text;
using LightHTML.Core;

namespace LightHTML.Visitors;

/// <summary>Експортує LightHTML у Markdown. Сховані елементи пропускаються.</summary>
public class MarkdownExportVisitor : ILightNodeVisitor
{
    private readonly StringBuilder _sb = new();
    private int _listLevel = -1;

    public string Result => _sb.ToString().Trim() + Environment.NewLine;

    public void VisitElement(LightElementNode e)
    {
        if (!e.State.RenderChildren) return;

        switch (e.TagName)
        {
            case "h1": case "h2": case "h3": case "h4": case "h5": case "h6":
                Block(new string('#', e.TagName[1] - '0') + " ", e);
                break;
            case "p":
                Block("", e);
                break;
            case "blockquote":
                Block("> ", e);
                break;
            case "ul": case "ol":
                _listLevel++;
                VisitChildren(e);
                _listLevel--;
                if (_listLevel < 0) _sb.AppendLine();
                break;
            case "li":
                var marker = e.Parent?.TagName == "ol" ? $"{IndexInParent(e) + 1}. " : "- ";
                _sb.Append(new string(' ', Math.Max(0, _listLevel) * 2)).Append(marker);
                AppendInline(e);
                _sb.AppendLine();
                // вкладені списки
                foreach (var nested in e.Children.OfType<LightElementNode>().Where(c => c.TagName is "ul" or "ol"))
                    nested.Accept(this);
                break;
            case "br":
                _sb.AppendLine();
                break;
            case "hr":
                _sb.AppendLine("---").AppendLine();
                break;
            default:
                VisitChildren(e);
                break;
        }
    }

    public void VisitText(LightTextNode text) => _sb.Append(text.Text);

    private void Block(string prefix, LightElementNode e)
    {
        _sb.Append(prefix);
        AppendInline(e);
        _sb.AppendLine().AppendLine();
    }

    private void VisitChildren(LightElementNode e)
    {
        foreach (var c in e.Children) c.Accept(this);
    }

    /// <summary>Рендер inline-вмісту: текст, b/strong, i/em, code, a.</summary>
    private void AppendInline(LightElementNode e)
    {
        foreach (var child in e.Children)
        {
            switch (child)
            {
                case LightTextNode t:
                    _sb.Append(t.Text);
                    break;
                case LightElementNode c when !c.State.RenderChildren:
                    break;
                case LightElementNode c when c.TagName is "b" or "strong":
                    _sb.Append("**"); AppendInline(c); _sb.Append("**");
                    break;
                case LightElementNode c when c.TagName is "i" or "em":
                    _sb.Append('*'); AppendInline(c); _sb.Append('*');
                    break;
                case LightElementNode c when c.TagName == "code":
                    _sb.Append('`'); AppendInline(c); _sb.Append('`');
                    break;
                case LightElementNode c when c.TagName == "a":
                    _sb.Append('['); AppendInline(c); _sb.Append("](")
                       .Append(c.Attributes.GetValueOrDefault("href", "#")).Append(')');
                    break;
                case LightElementNode c when c.TagName is "ul" or "ol":
                    break; // обробляються окремо
                case LightElementNode c:
                    AppendInline(c);
                    break;
            }
        }
    }

    private static int IndexInParent(LightElementNode e) =>
        e.Parent!.Children.OfType<LightElementNode>().ToList().IndexOf(e);
}
