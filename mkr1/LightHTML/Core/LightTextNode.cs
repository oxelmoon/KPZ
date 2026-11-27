using System.Net;
using LightHTML.Visitors;

namespace LightHTML.Core;

public class LightTextNode : LightNode
{
    public string Text { get; private set; }

    public LightTextNode(string text)
    {
        Text = text;
    }

    public void SetText(string text) => Text = text;

    protected override string RenderCore()
    {
        var encoded = WebUtility.HtmlEncode(Text);
        OnTextRendered(encoded);
        return encoded;
    }

    public override string InnerHTML => WebUtility.HtmlEncode(Text);

    /// <summary>Хук: текст вузла відрендерено.</summary>
    protected virtual void OnTextRendered(string text) { }

    public override void Accept(ILightNodeVisitor visitor) => visitor.VisitText(this);
}
