using System.Text;
using LightHTML.States;
using LightHTML.Visitors;

namespace LightHTML.Core;

public class LightElementNode : LightNode
{
    private readonly List<string> _classes = new();
    private readonly Dictionary<string, string> _styles = new();
    private readonly Dictionary<string, string> _attributes = new();
    private readonly List<LightNode> _children = new();

    public string TagName { get; }
    public DisplayType Display { get; }
    public TagType TagType { get; }

    public IReadOnlyList<string> CssClasses => _classes;
    public IReadOnlyDictionary<string, string> Styles => _styles;
    public IReadOnlyDictionary<string, string> Attributes => _attributes;
    public IReadOnlyList<LightNode> Children => _children;

    /// <summary>Поточний стан елемента (патерн Стейт).</summary>
    public IElementState State { get; private set; } = VisibleState.Instance;

    public LightElementNode(string tagName, DisplayType display = DisplayType.Block, TagType tagType = TagType.Paired)
    {
        TagName = tagName;
        Display = display;
        TagType = tagType;
    }

    // ---------- Класи / стилі / атрибути ----------

    public bool AddCssClass(string cssClass)
    {
        if (_classes.Contains(cssClass)) return false;
        _classes.Add(cssClass);
        return true;
    }

    public bool RemoveCssClass(string cssClass) => _classes.Remove(cssClass);

    public void SetStyle(string property, string value) => _styles[property] = value;
    public bool RemoveStyle(string property) => _styles.Remove(property);

    public void SetAttribute(string name, string value) => _attributes[name] = value;
    public bool RemoveAttribute(string name) => _attributes.Remove(name);

    // ---------- Діти ----------

    public void AddChild(LightNode child) => InsertChild(_children.Count, child);

    public void InsertChild(int index, LightNode child)
    {
        if (TagType == TagType.Single)
            throw new InvalidOperationException($"<{TagName}/> is a single tag and cannot have children.");
        child.Parent?.RemoveChild(child);
        _children.Insert(index, child);
        child.AttachTo(this);
    }

    /// <returns>Індекс, з якого видалено дитину, або -1.</returns>
    public int RemoveChild(LightNode child)
    {
        int index = _children.IndexOf(child);
        if (index < 0) return -1;
        _children.RemoveAt(index);
        child.DetachFrom(this);
        return index;
    }

    // ---------- State ----------

    public bool Show() => State.Show(this);
    public bool Hide() => State.Hide(this);
    public bool Disable() => State.Disable(this);
    public bool Enable() => State.Enable(this);

    // Викликається лише станами (і командами для Undo).
    internal void TransitionTo(IElementState next)
    {
        if (ReferenceEquals(State, next)) return;
        var previous = State;
        State = next;
        OnStateChanged(previous, next);
    }

    // ---------- Template Method: кроки рендерингу ----------

    protected override string RenderCore()
    {
        var sb = new StringBuilder();
        sb.Append('<').Append(TagName);

        sb.Append(BuildClassAttribute());
        OnClassListApplied(_classes);

        sb.Append(BuildStyleAttribute());
        OnStylesApplied(EffectiveStyles());

        sb.Append(BuildOtherAttributes());

        if (TagType == TagType.Single)
            return sb.Append("/>").ToString();

        sb.Append('>');
        var inner = InnerHTML;
        OnChildrenRendered(inner);
        sb.Append(inner);
        sb.Append("</").Append(TagName).Append('>');
        return sb.ToString();
    }

    public override string InnerHTML
    {
        get
        {
            if (!State.RenderChildren) return State.Placeholder;
            var sb = new StringBuilder();
            foreach (var child in _children)
                sb.Append(child.Render());
            return sb.ToString();
        }
    }

    /// <summary>Відкривальний тег без виклику хуків (потрібен відвідувачам).</summary>
    public string StartTag =>
        $"<{TagName}{BuildClassAttribute()}{BuildStyleAttribute()}{BuildOtherAttributes()}{(TagType == TagType.Single ? "/" : "")}>";

    public string EndTag => TagType == TagType.Single ? "" : $"</{TagName}>";

    private string BuildClassAttribute() =>
        _classes.Count > 0 ? $" class=\"{string.Join(" ", _classes)}\"" : "";

    private Dictionary<string, string> EffectiveStyles()
    {
        var result = new Dictionary<string, string>(_styles);
        foreach (var (k, v) in State.ExtraStyles) result[k] = v;
        return result;
    }

    private string BuildStyleAttribute()
    {
        var styles = EffectiveStyles();
        return styles.Count > 0
            ? $" style=\"{string.Join(" ", styles.Select(s => $"{s.Key}: {s.Value};"))}\""
            : "";
    }

    private string BuildOtherAttributes()
    {
        var attrs = new Dictionary<string, string>(_attributes);
        foreach (var (k, v) in State.ExtraAttributes) attrs[k] = v;
        return string.Concat(attrs.Select(a => $" {a.Key}=\"{a.Value}\""));
    }

    // ---------- Додаткові хуки елемента ----------

    protected virtual void OnClassListApplied(IReadOnlyList<string> classes) { }
    protected virtual void OnStylesApplied(IReadOnlyDictionary<string, string> styles) { }
    protected virtual void OnChildrenRendered(string innerHtml) { }
    protected virtual void OnStateChanged(IElementState from, IElementState to) { }

    // ---------- Visitor ----------

    public override void Accept(ILightNodeVisitor visitor) => visitor.VisitElement(this);
}
