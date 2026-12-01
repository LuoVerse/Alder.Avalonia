using System.Windows.Input;

namespace AlderScenarioApp.ViewModels;

internal sealed class SampleCommand(Action<object?> execute, Func<bool>? canExecute = null) : ICommand
{
    public SampleCommand(Action execute, Func<bool>? canExecute = null) : this(_ => execute(), canExecute) { }

    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;
    public void Execute(object? parameter)
    {
        if (CanExecute(parameter))
            execute(parameter);
    }

    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
