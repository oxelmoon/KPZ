namespace LightHTML.Commands;

/// <summary>Invoker: виконує команди та зберігає історію для Undo/Redo.</summary>
public class CommandHistory
{
    private readonly Stack<ICommand> _undo = new();
    private readonly Stack<ICommand> _redo = new();

    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;
    public IEnumerable<string> History => _undo.Reverse().Select(c => c.Description);

    public void Execute(ICommand command)
    {
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public string? Undo()
    {
        if (!CanUndo) return null;
        var c = _undo.Pop();
        c.Undo();
        _redo.Push(c);
        return c.Description;
    }

    public string? Redo()
    {
        if (!CanRedo) return null;
        var c = _redo.Pop();
        c.Execute();
        _undo.Push(c);
        return c.Description;
    }
}
