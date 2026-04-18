using System.Collections.Generic;

public class LightElementFactory
{
    private readonly Dictionary<string, LightElementNode> _elements = new();

    public LightElementNode GetElement(string tagName, DisplayType display, TagType tagType)
    {
        var key = $"{tagName}_{display}_{tagType}";
        if (!_elements.ContainsKey(key))
        {
            _elements[key] = new LightElementNode(tagName, display, tagType);
        }
        return _elements[key];
    }

    public int Count => _elements.Count;
}
