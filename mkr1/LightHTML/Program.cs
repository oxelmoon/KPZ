using System.Text;
using LightHTML.Commands;
using LightHTML.Core;
using LightHTML.Iterators;
using LightHTML.Visitors;

Console.OutputEncoding = Encoding.UTF8;

// ============================================================
// Допоміжні функції для побудови документа
// ============================================================
static LightElementNode El(string tag, params LightNode[] children)
{
    var e = new LightElementNode(tag);
    foreach (var c in children) e.AddChild(c);
    return e;
}

static LightElementNode Inline(string tag, params LightNode[] children)
{
    var e = new LightElementNode(tag, DisplayType.Inline);
    foreach (var c in children) e.AddChild(c);
    return e;
}

static LightTextNode T(string text) => new(text);

static void Header(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine();
    Console.WriteLine(new string('=', 70));
    Console.WriteLine("  " + title);
    Console.WriteLine(new string('=', 70));
    Console.ResetColor();
}

static string Describe(LightNode n) => n switch
{
    LightElementNode e => $"<{e.TagName}>",
    LightTextNode t => $"\"{t.Text}\"",
    _ => n.ToString()!
};

// Документ, на якому демонструємо всі патерни
var link = Inline("a", T("репозиторій"));
link.SetAttribute("href", "https://example.com/lighthtml");

var nestedList = El("ul", El("li", T("Глибина")), El("li", T("Ширина")));

var document = El("div",
    El("h1", T("LightHTML 2.0")),
    El("p", T("Мова розмітки з "), Inline("b", T("патернами")), T(" проєктування. Див. "), link, T(".")),
    El("h2", T("Можливості")),
    El("ul",
        El("li", T("Хуки життєвого циклу")),
        El("li", T("Обхід дерева"), nestedList),
        El("li", T("Undo / Redo"))),
    new LightElementNode("hr", DisplayType.Block, TagType.Single),
    El("blockquote", T("Код — це поезія.")));
document.AddCssClass("page");

// ============================================================
// 1. ШАБЛОННИЙ МЕТОД — хуки життєвого циклу
// ============================================================
Header("1. Template Method: lifecycle hooks");

Console.WriteLine("Створюємо TracedElementNode-и (перевизначають хуки):");
var card = new TracedElementNode("section");
var title = new TracedElementNode("h3");
var text = new TracedTextNode("Привіт, хуки!");

Console.WriteLine("\nВставляємо вузли:");
title.AddChild(text);
card.AddChild(title);
card.AddCssClass("card");
card.SetStyle("padding", "8px");

Console.WriteLine("\nРендеримо — алгоритм Render() незмінний, викликаються лише хуки:");
var html = card.Render();
Console.WriteLine($"Результат: {html}");

Console.WriteLine("\nВидаляємо заголовок:");
card.RemoveChild(title);

// ============================================================
// 2. ІТЕРАТОР — обхід у глибину та в ширину
// ============================================================
Header("2. Iterator: depth-first & breadth-first");

Console.WriteLine("Depth-first (ручне використання ILightNodeIterator):");
var dfs = document.CreateIterator(TraversalOrder.DepthFirst);
while (dfs.HasNext())
{
    var node = dfs.Next();
    Console.WriteLine($"{new string(' ', node.Depth * 2)}{Describe(node)}");
}

Console.WriteLine("\nBreadth-first (через foreach над Traverse):");
int lastDepth = -1;
foreach (var node in document.Traverse(TraversalOrder.BreadthFirst))
{
    if (node.Depth != lastDepth)
    {
        lastDepth = node.Depth;
        Console.Write($"\n  рівень {lastDepth}: ");
    }
    Console.Write(Describe(node) + " ");
}
Console.WriteLine();

Console.WriteLine("\nІтератор + LINQ: усі <li> з текстом");
var items = document.Traverse()
    .OfType<LightElementNode>()
    .Where(e => e.TagName == "li")
    .Select(e => e.Children.OfType<LightTextNode>().First().Text);
Console.WriteLine("  " + string.Join(" | ", items));

// ============================================================
// 3. КОМАНДА — редагування з Undo/Redo
// ============================================================
Header("3. Command: editing with Undo / Redo");

var history = new CommandHistory();
var featureList = (LightElementNode)document.Children[3];
var newItem = El("li", T("Експорт у Markdown"));
var heading = (LightTextNode)((LightElementNode)document.Children[0]).Children[0];

history.Execute(new AddChildCommand(featureList, newItem));
history.Execute(new SetStyleCommand(featureList, "color", "teal"));
history.Execute(new SetTextCommand(heading, "LightHTML 3.0"));
history.Execute(new MacroCommand("Highlight quote",
    new AddClassCommand((LightElementNode)document.Children[5], "highlight"),
    new SetStyleCommand((LightElementNode)document.Children[5], "font-style", "italic")));

Console.WriteLine("Історія:");
foreach (var h in history.History) Console.WriteLine("  • " + h);
Console.WriteLine($"\nПісля команд:\n{document.Children[0].Render()}\n{featureList.Render()}\n{document.Children[5].Render()}");

Console.WriteLine($"\nUndo: {history.Undo()}");
Console.WriteLine($"Undo: {history.Undo()}");
Console.WriteLine($"Undo: {history.Undo()}");
Console.WriteLine($"\nПісля 3×Undo:\n{document.Children[0].Render()}\n{featureList.Render()}\n{document.Children[5].Render()}");

Console.WriteLine($"\nRedo: {history.Redo()}");
Console.WriteLine($"Після Redo: {featureList.StartTag}");

// ============================================================
// 4. СТЕЙТ — Visible / Hidden / Disabled
// ============================================================
Header("4. State: Visible / Hidden / Disabled");

var button = new TracedElementNode("button", DisplayType.Inline);
button.AddChild(T("Надіслати"));

void TryTransition(string action, Func<bool> transition)
{
    var before = button.State.Name;
    var ok = transition();
    Console.WriteLine($"{action,-9} {before,-8} -> {button.State.Name,-8} {(ok ? "OK" : "ВІДХИЛЕНО станом")}");
    Console.WriteLine($"          {button.Render()}");
}

HookLog.Enabled = false; // ховаємо шум рендерингу, лишимо тільки зміни стану
TryTransition("Disable", button.Disable);
TryTransition("Hide", button.Hide);      // з Disabled сховати не можна
TryTransition("Enable", button.Enable);
TryTransition("Hide", button.Hide);
TryTransition("Disable", button.Disable); // з Hidden вимкнути не можна
TryTransition("Show", button.Show);

Console.WriteLine("\nЗміна стану як команда (можна скасувати):");
var hideList = new ChangeStateCommand(featureList, "Hide", e => e.Hide());
history.Execute(hideList);
Console.WriteLine($"  {featureList.Render()}");
history.Undo();
Console.WriteLine($"  Undo -> {featureList.State.Name}");

// ============================================================
// 5. ВІДВІДУВАЧ — статистика, pretty-print, Markdown
// ============================================================
Header("5. Visitor: statistics, pretty print, Markdown export");

((LightElementNode)document.Children[2]).Hide(); // сховаємо <h2>, щоб побачити вплив стану

var stats = new StatisticsVisitor();
document.Accept(stats);
Console.WriteLine("StatisticsVisitor:\n  " + stats.ToString().Replace("\n", "\n  "));

var pretty = new PrettyPrintVisitor();
document.Accept(pretty);
Console.WriteLine("\nPrettyPrintVisitor:\n" + pretty.Result);

var md = new MarkdownExportVisitor();
document.Accept(md);
Console.WriteLine("MarkdownExportVisitor:\n" + md.Result);

Console.WriteLine("Звичайний OuterHTML (для порівняння):");
Console.WriteLine(document.OuterHTML);
