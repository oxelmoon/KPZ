using LightHTML.Core;
using LightHTML.States;

namespace LightHTML.Commands;

public class AddChildCommand : ICommand
{
    private readonly LightElementNode _parent;
    private readonly LightNode _child;

    public AddChildCommand(LightElementNode parent, LightNode child)
    {
        _parent = parent;
        _child = child;
    }

    public string Description => $"Add {Describe(_child)} to <{_parent.TagName}>";
    public void Execute() => _parent.AddChild(_child);
    public void Undo() => _parent.RemoveChild(_child);

    internal static string Describe(LightNode n) =>
        n is LightElementNode e ? $"<{e.TagName}>" : $"text \"{((LightTextNode)n).Text}\"";
}

public class RemoveChildCommand : ICommand
{
    private readonly LightElementNode _parent;
    private readonly LightNode _child;
    private int _index = -1;

    public RemoveChildCommand(LightElementNode parent, LightNode child)
    {
        _parent = parent;
        _child = child;
    }

    public string Description => $"Remove {AddChildCommand.Describe(_child)} from <{_parent.TagName}>";
    public void Execute() => _index = _parent.RemoveChild(_child);
    public void Undo()
    {
        if (_index >= 0) _parent.InsertChild(_index, _child);
    }
}

public class AddClassCommand : ICommand
{
    private readonly LightElementNode _element;
    private readonly string _cssClass;
    private bool _added;

    public AddClassCommand(LightElementNode element, string cssClass)
    {
        _element = element;
        _cssClass = cssClass;
    }

    public string Description => $"Add class '{_cssClass}' to <{_element.TagName}>";
    public void Execute() => _added = _element.AddCssClass(_cssClass);
    public void Undo()
    {
        if (_added) _element.RemoveCssClass(_cssClass);
    }
}

public class SetStyleCommand : ICommand
{
    private readonly LightElementNode _element;
    private readonly string _property;
    private readonly string _value;
    private string? _previous;

    public SetStyleCommand(LightElementNode element, string property, string value)
    {
        _element = element;
        _property = property;
        _value = value;
    }

    public string Description => $"Set style {_property}: {_value} on <{_element.TagName}>";

    public void Execute()
    {
        _previous = _element.Styles.TryGetValue(_property, out var old) ? old : null;
        _element.SetStyle(_property, _value);
    }

    public void Undo()
    {
        if (_previous is null) _element.RemoveStyle(_property);
        else _element.SetStyle(_property, _previous);
    }
}

public class SetTextCommand : ICommand
{
    private readonly LightTextNode _node;
    private readonly string _text;
    private string _previous = "";

    public SetTextCommand(LightTextNode node, string text)
    {
        _node = node;
        _text = text;
    }

    public string Description => $"Change text \"{_previous}\" -> \"{_text}\"";
    public void Execute()
    {
        _previous = _node.Text;
        _node.SetText(_text);
    }
    public void Undo() => _node.SetText(_previous);
}

/// <summary>Зміна стану елемента через стейт-машину (Hide/Show/Disable/Enable).</summary>
public class ChangeStateCommand : ICommand
{
    private readonly LightElementNode _element;
    private readonly Func<LightElementNode, bool> _transition;
    private readonly string _name;
    private IElementState? _previous;

    public ChangeStateCommand(LightElementNode element, string name, Func<LightElementNode, bool> transition)
    {
        _element = element;
        _name = name;
        _transition = transition;
    }

    public bool Succeeded { get; private set; }
    public string Description => $"{_name} <{_element.TagName}>";

    public void Execute()
    {
        _previous = _element.State;
        Succeeded = _transition(_element);
    }

    public void Undo()
    {
        if (Succeeded && _previous != null) _element.TransitionTo(_previous);
    }
}

/// <summary>Макрокоманда: група команд, що виконуються і скасовуються як одна.</summary>
public class MacroCommand : ICommand
{
    private readonly ICommand[] _commands;

    public MacroCommand(string description, params ICommand[] commands)
    {
        Description = description;
        _commands = commands;
    }

    public string Description { get; }

    public void Execute()
    {
        foreach (var c in _commands) c.Execute();
    }

    public void Undo()
    {
        for (int i = _commands.Length - 1; i >= 0; i--) _commands[i].Undo();
    }
}
