using LightHTML.Core;

namespace LightHTML.Iterators;

/// <summary>Обхід у глибину (pre-order) на основі стеку.</summary>
public class DepthFirstIterator : ILightNodeIterator
{
    private readonly LightNode _root;
    private readonly Stack<LightNode> _stack = new();

    public DepthFirstIterator(LightNode root)
    {
        _root = root;
        Reset();
    }

    public bool HasNext() => _stack.Count > 0;

    public LightNode Next()
    {
        if (!HasNext()) throw new InvalidOperationException("Iteration finished.");
        var node = _stack.Pop();
        if (node is LightElementNode element)
        {
            // у зворотному порядку, щоб першою вийшла перша дитина
            for (int i = element.Children.Count - 1; i >= 0; i--)
                _stack.Push(element.Children[i]);
        }
        return node;
    }

    public void Reset()
    {
        _stack.Clear();
        _stack.Push(_root);
    }
}
