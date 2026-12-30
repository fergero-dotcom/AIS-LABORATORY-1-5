using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace F1DriverSystem.Shared
{
    public interface IDriverEditScreen : INotifyPropertyChanged
    {
        string Title { get; }

        EditableDriverDto Driver { get; }

        IReadOnlyList<string> Teams { get; }

        string Status { get; }

        ICommand SaveCommand { get; }

        ICommand CancelCommand { get; }
    }
}
