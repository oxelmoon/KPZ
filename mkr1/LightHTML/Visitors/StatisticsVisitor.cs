using LightHTML.Core;

namespace LightHTML.Visitors;

/// <summary>Збирає статистику документа.</summary>
public class StatisticsVisitor : ILightNodeVisitor
{
    private int _depth;

    public Dictionary<string, int> TagCounts { get; } = new();
    public int ElementCount { get; private set; }
    public int TextNodeCount { get; private set; }
    public int CharacterCount { get; private set; }
    public int MaxDepth { get; private set; }
    public int HiddenElements { get; private set; }

    public void VisitElement(LightElementNode element)
    {
        ElementCount++;
        TagCounts[element.TagName] = TagCounts.GetValueOrDefault(element.TagName) + 1;
        if (element.State is States.HiddenState) HiddenElements++;
        MaxDepth = Math.Max(MaxDepth, _depth);

        _depth++;
        foreach (var child in element.Children) child.Accept(this);
        _depth--;
    }

    public void VisitText(LightTextNode text)
    {
        TextNodeCount++;
        CharacterCount += text.Text.Length;
        MaxDepth = Math.Max(MaxDepth, _depth);
    }

    public override string ToString() =>
        $"elements: {ElementCount}, text nodes: {TextNodeCount}, characters: {CharacterCount}, " +
        $"max depth: {MaxDepth}, hidden: {HiddenElements}\n" +
        $"tags: {string.Join(", ", TagCounts.OrderByDescending(t => t.Value).Select(t => $"{t.Key}×{t.Value}"))}";
}
