using LightHTML.Core;

namespace LightHTML.States;

/// <summary>
/// СТЕЙТ: стан елемента визначає (1) як він рендериться і
/// (2) які переходи дозволені. Елемент делегує ці рішення поточному стану.
/// </summary>
public interface IElementState
{
    string Name { get; }

    IReadOnlyDictionary<string, string> ExtraStyles { get; }
    IReadOnlyDictionary<string, string> ExtraAttributes { get; }
    bool RenderChildren { get; }
    string Placeholder { get; }

    bool Show(LightElementNode element);
    bool Hide(LightElementNode element);
    bool Disable(LightElementNode element);
    bool Enable(LightElementNode element);
}

/// <summary>Базовий клас: за замовчуванням перехід заборонено.</summary>
public abstract class ElementStateBase : IElementState
{
    protected static readonly IReadOnlyDictionary<string, string> None = new Dictionary<string, string>();

    public abstract string Name { get; }
    public virtual IReadOnlyDictionary<string, string> ExtraStyles => None;
    public virtual IReadOnlyDictionary<string, string> ExtraAttributes => None;
    public virtual bool RenderChildren => true;
    public virtual string Placeholder => "";

    public virtual bool Show(LightElementNode element) => false;
    public virtual bool Hide(LightElementNode element) => false;
    public virtual bool Disable(LightElementNode element) => false;
    public virtual bool Enable(LightElementNode element) => false;

    public override string ToString() => Name;
}

/// <summary>Звичайний видимий елемент. Можна сховати або вимкнути.</summary>
public sealed class VisibleState : ElementStateBase
{
    public static readonly VisibleState Instance = new();
    private VisibleState() { }

    public override string Name => "Visible";

    public override bool Hide(LightElementNode e) { e.TransitionTo(HiddenState.Instance); return true; }
    public override bool Disable(LightElementNode e) { e.TransitionTo(DisabledState.Instance); return true; }
}

/// <summary>Схований елемент: display:none, діти не рендеряться. Можна лише показати.</summary>
public sealed class HiddenState : ElementStateBase
{
    public static readonly HiddenState Instance = new();
    private HiddenState() { }

    public override string Name => "Hidden";
    public override IReadOnlyDictionary<string, string> ExtraStyles { get; } =
        new Dictionary<string, string> { ["display"] = "none" };
    public override IReadOnlyDictionary<string, string> ExtraAttributes { get; } =
        new Dictionary<string, string> { ["aria-hidden"] = "true" };
    public override bool RenderChildren => false;
    public override string Placeholder => "<!-- hidden -->";

    public override bool Show(LightElementNode e) { e.TransitionTo(VisibleState.Instance); return true; }
}

/// <summary>Вимкнений елемент: атрибут disabled, напівпрозорий. Спершу треба увімкнути.</summary>
public sealed class DisabledState : ElementStateBase
{
    public static readonly DisabledState Instance = new();
    private DisabledState() { }

    public override string Name => "Disabled";
    public override IReadOnlyDictionary<string, string> ExtraStyles { get; } =
        new Dictionary<string, string> { ["opacity"] = "0.5" };
    public override IReadOnlyDictionary<string, string> ExtraAttributes { get; } =
        new Dictionary<string, string> { ["disabled"] = "disabled" };

    public override bool Enable(LightElementNode e) { e.TransitionTo(VisibleState.Instance); return true; }
}
