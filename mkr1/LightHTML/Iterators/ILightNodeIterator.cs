using LightHTML.Core;

namespace LightHTML.Iterators;

public enum TraversalOrder
{
    DepthFirst,
    BreadthFirst
}

/// <summary>ІТЕРАТОР: єдиний інтерфейс обходу дерева незалежно від алгоритму.</summary>
public interface ILightNodeIterator
{
    bool HasNext();
    LightNode Next();
    void Reset();
}
