namespace LightHTML.Core;

/// <summary>Простий журнал, у який пишуть демонстраційні вузли з хуками.</summary>
public static class HookLog
{
    public static bool Enabled { get; set; } = true;
    public static void Write(string message)
    {
        if (!Enabled) return;
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"   [hook] {message}");
        Console.ForegroundColor = old;
    }
}

/// <summary>
/// Елемент, що перевизначає ВСІ хуки шаблонного методу і логує їх виклики.
/// Алгоритм рендерингу при цьому лишається незмінним — у цьому суть патерну.
/// </summary>
public class TracedElementNode : LightElementNode
{
    public TracedElementNode(string tagName, DisplayType display = DisplayType.Block, TagType tagType = TagType.Paired)
        : base(tagName, display, tagType) { }

    protected override void OnCreated() => HookLog.Write($"OnCreated ({GetType().Name})");
    protected override void OnInserted(LightElementNode parent) => HookLog.Write($"<{TagName}> OnInserted into <{parent.TagName}>");
    protected override void OnRemoved(LightElementNode parent) => HookLog.Write($"<{TagName}> OnRemoved from <{parent.TagName}>");
    protected override void OnBeforeRender() => HookLog.Write($"<{TagName}> OnBeforeRender");
    protected override void OnClassListApplied(IReadOnlyList<string> classes) => HookLog.Write($"<{TagName}> OnClassListApplied [{string.Join(", ", classes)}]");
    protected override void OnStylesApplied(IReadOnlyDictionary<string, string> styles) => HookLog.Write($"<{TagName}> OnStylesApplied ({styles.Count} styles)");
    protected override void OnChildrenRendered(string innerHtml) => HookLog.Write($"<{TagName}> OnChildrenRendered ({innerHtml.Length} chars)");
    protected override void OnRendered(string html) => HookLog.Write($"<{TagName}> OnRendered");
    protected override void OnStateChanged(States.IElementState from, States.IElementState to) => HookLog.Write($"<{TagName}> OnStateChanged {from.Name} -> {to.Name}");
}

public class TracedTextNode : LightTextNode
{
    public TracedTextNode(string text) : base(text) { }

    protected override void OnInserted(LightElementNode parent) => HookLog.Write($"\"{Text}\" OnInserted into <{parent.TagName}>");
    protected override void OnTextRendered(string text) => HookLog.Write($"OnTextRendered \"{text}\"");
}
