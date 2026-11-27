using LightHTML.Core;

namespace LightHTML.Iterators;

/// <summary>Обхід у ширину (по рівнях) на основі черги.</summary>
public class BreadthFirstIterator : ILightNodeIterator
{
    private readonly LightNode _root;
    private readonly Queue<LightNode> _queue = new();

    public BreadthFirstIterator(LightNode root)
    {
        _root = root;
        Reset();
    }

    public bool HasNext() => _queue.Count > 0;

    public LightNode Next()
    {
        if (!HasNext()) throw new InvalidOperationException("Iteration finished.");
        var node = _queue.Dequeue();
        if (node is LightElementNode element)
            foreach (var child in element.Children)
                _queue.Enqueue(child);
        return node;
    }

    public void Reset()
    {
        _queue.Clear();
        _queue.Enqueue(_root);
    }
}
