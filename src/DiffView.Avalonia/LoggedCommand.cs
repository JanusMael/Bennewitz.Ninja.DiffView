using System.Windows.Input;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// A command as one of the library's surfaces hands it out — a key binding, a menu's entry — which writes
/// the act before running it and, where the act has an outcome to say, says it after. Plan 00037's
/// decision 6: the library writes what its user did on its own surfaces, so every host gets the lines by
/// raising one category.
/// </summary>
/// <remarks>
/// ⛔ <paramref name="before"/> runs BEFORE the command and <paramref name="after"/> after, and the order
/// of each is load-bearing. What a command was asked to do is written with the selection as it was found,
/// which the command may clear; where a navigation landed does not exist until it has run. And a command
/// that throws has its line written first, so a log that ends there says what was being done.
/// <para>
/// Only what the surface hands out is wrapped. <see cref="SideBySideDiffView.CommandFor"/> answers the
/// bare command, so a host that runs one from its own button writes its own line, as the demo's menu does.
/// </para>
/// </remarks>
internal sealed class LoggedCommand(ICommand inner, Action before, Action? after = null) : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => inner.CanExecuteChanged += value;
        remove => inner.CanExecuteChanged -= value;
    }

    /// <summary>The command this writes for.</summary>
    public ICommand Inner => inner;

    public bool CanExecute(object? parameter) => inner.CanExecute(parameter);

    public void Execute(object? parameter)
    {
        before();
        inner.Execute(parameter);
        after?.Invoke();
    }
}
