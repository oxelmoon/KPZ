using LightHTML.Iterators;
using LightHTML.Visitors;

namespace LightHTML.Core;

/// <summary>
/// Базовий вузол LightHTML.
/// ШАБЛОННИЙ МЕТОД: <see cref="Render"/> фіксує скелет алгоритму рендерингу
/// (before-hook → RenderCore → after-hook), а підкласи перевизначають лише
/// абстрактний крок <see cref="RenderCore"/> та віртуальні хуки життєвого циклу.
/// </summary>
public abstract class LightNode
{
    public LightElementNode? Parent { get; private set; }

    protected LightNode()
    {
        // Хук життєвого циклу: вузол щойно створено.
        // (Підкласи-нащадки не повинні тут покладатися на поля власного конструктора.)
        OnCreated();
    }

    // ---------- Template Method ----------

    public string Render()
    {
        OnBeforeRender();
        var html = RenderCore();
        OnRendered(html);
        return html;
    }

    /// <summary>Змінний крок алгоритму — реалізують нащадки.</summary>
    protected abstract string RenderCore();

    public string OuterHTML => Render();
    public abstract string InnerHTML { get; }

    // ---------- Lifecycle hooks (порожні за замовчуванням) ----------

    protected virtual void OnCreated() { }
    protected virtual void OnInserted(LightElementNode parent) { }
    protected virtual void OnRemoved(LightElementNode parent) { }
    protected virtual void OnBeforeRender() { }
    protected virtual void OnRendered(string html) { }

    // Викликаються батьківським елементом при вставці/видаленні.
    internal void AttachTo(LightElementNode parent)
    {
        Parent = parent;
        OnInserted(parent);
    }

    internal void DetachFrom(LightElementNode parent)
    {
        Parent = null;
        OnRemoved(parent);
    }

    // ---------- Visitor ----------

    public abstract void Accept(ILightNodeVisitor visitor);

    // ---------- Iterator ----------

    public ILightNodeIterator CreateIterator(TraversalOrder order = TraversalOrder.DepthFirst) =>
        order switch
        {
            TraversalOrder.DepthFirst => new DepthFirstIterator(this),
            TraversalOrder.BreadthFirst => new BreadthFirstIterator(this),
            _ => throw new ArgumentOutOfRangeException(nameof(order))
        };

    /// <summary>Обгортка над ітератором, щоб можна було писати foreach / LINQ.</summary>
    public IEnumerable<LightNode> Traverse(TraversalOrder order = TraversalOrder.DepthFirst)
    {
        var it = CreateIterator(order);
        while (it.HasNext())
            yield return it.Next();
    }

    public int Depth
    {
        get
        {
            int d = 0;
            for (var p = Parent; p != null; p = p.Parent) d++;
            return d;
        }
    }
}
