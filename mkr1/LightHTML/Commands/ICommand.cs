namespace LightHTML.Commands;

/// <summary>КОМАНДА: операція над DOM, яку можна виконати та скасувати.</summary>
public interface ICommand
{
    string Description { get; }
    void Execute();
    void Undo();
}
