namespace UINLibrary.Application.UndoRedo;

public interface ICommand
{
    Task ExecuteAsync();
    Task UnExecuteAsync();
}
