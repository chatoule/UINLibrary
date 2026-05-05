namespace UINLibrary.Application.UndoRedo;

public class UndoRedoManager
{
    private static readonly Stack<ICommand> _undoStack = new();
    private static readonly Stack<ICommand> _redoStack = new();

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public async Task ExecuteAsync(ICommand command)
    {
        await command.ExecuteAsync();
        _undoStack.Push(command);
        _redoStack.Clear();
    }

    public async Task UndoAsync()
    {
        if (!CanUndo) return;
        var command = _undoStack.Pop();
        await command.UnExecuteAsync();
        _redoStack.Push(command);
    }

    public async Task RedoAsync()
    {
        if (!CanRedo) return;
        var command = _redoStack.Pop();
        await command.ExecuteAsync();
        _undoStack.Push(command);
    }
}