using System;
using System.Windows.Input;

namespace DiscSoft.NET.Common.Utils.Clases
{
    /// <summary>Command without a parameter.</summary>
    public class RelayCommand(Action execute, Func<bool> canExecute = null)
        : RelayCommand<object>(_ => execute(), canExecute == null ? null : _ => canExecute());

    /// <summary>Command that runs a delegate. WPF asks again whether it can run after any user input.</summary>
    public class RelayCommand<T>(Action<T> execute, Func<T, bool> canExecute = null) : ICommand
    {
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object parameter) => canExecute == null || canExecute((T)parameter);

        public void Execute(object parameter) => execute((T)parameter);
    }
}
