using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace F1DriverSystem.Shared
{
    public interface IDriversScreen : INotifyPropertyChanged
    {
        BindingList<EditableDriverDto> Drivers { get; }

        EditableDriverDto SelectedDriver { get; set; }

        EditableDriverDto Draft { get; }

        IReadOnlyList<string> Teams { get; }

        string FilterTeam { get; set; }

        string AveragePoints { get; }

        string Status { get; }

        ICommand LoadCommand { get; }

        ICommand FilterCommand { get; }

        ICommand AverageCommand { get; }

        ICommand NewCommand { get; }

        ICommand EditCommand { get; }

        ICommand DeleteCommand { get; }

        ICommand SaveCommand { get; }

        ICommand CancelCommand { get; }
    }
}
