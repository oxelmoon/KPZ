# Лабораторна робота №4 — LightHTML 2.0 (поведінкові патерни)

Продовження мови розмітки LightHTML з ЛР №3. Нові можливості реалізовано через
5 шаблонів проєктування.

| Патерн | Фіча | Файли |
|---|---|---|
| **Шаблонний метод** | `LightNode.Render()` — незмінний скелет рендерингу з хуками життєвого циклу: `OnCreated`, `OnInserted`, `OnRemoved`, `OnBeforeRender`, `OnClassListApplied`, `OnStylesApplied`, `OnChildrenRendered`, `OnTextRendered`, `OnRendered`, `OnStateChanged`. `TracedElementNode` / `TracedTextNode` перевизначають хуки і логують їх. | `Core/LightNode.cs`, `Core/LightElementNode.cs`, `Core/LightTextNode.cs`, `Core/HookLog.cs` |
| **Ітератор** | Обхід документа в глибину (`DepthFirstIterator`, стек) і в ширину (`BreadthFirstIterator`, черга) через спільний інтерфейс `ILightNodeIterator`. `node.Traverse(order)` дає `IEnumerable` для `foreach`/LINQ. | `Iterators/*` |
| **Команда** | Редагування DOM з Undo/Redo: `AddChild`, `RemoveChild`, `AddClass`, `SetStyle`, `SetText`, `ChangeState`, `MacroCommand`; invoker — `CommandHistory`. | `Commands/*` |
| **Стейт** | Стан елемента `Visible` / `Hidden` / `Disabled` змінює рендеринг (`display:none`, `disabled`, приховані діти) і сам вирішує, які переходи дозволені (напр., вимкнений елемент не можна сховати). | `States/IElementState.cs` |
| **Відвідувач** | Нові операції без зміни класів вузлів: `StatisticsVisitor` (статистика), `PrettyPrintVisitor` (форматований HTML), `MarkdownExportVisitor` (експорт у Markdown). | `Visitors/*` |

## Запуск

```
cd Lab4
dotnet run --project LightHTML
```

`Program.cs` демонструє кожен патерн окремим розділом.
