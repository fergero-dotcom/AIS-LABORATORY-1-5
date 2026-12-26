using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace F1DriverSystem.Shared
{
    /// <summary>
    /// Описывает данные и команды экрана гонщиков. Через этот контракт View работает с ViewModel.
    /// </summary>
    public interface IDriversScreen : INotifyPropertyChanged
    {
        /// <summary>Гонщики, показанные в таблице.</summary>
        BindingList<EditableDriverDto> Drivers { get; }

        /// <summary>Выбранный в таблице гонщик или null.</summary>
        EditableDriverDto SelectedDriver { get; set; }

        /// <summary>Черновик добавляемого или изменяемого гонщика; null, если правки нет.</summary>
        EditableDriverDto Draft { get; }

        /// <summary>Команды для списков выбора.</summary>
        IReadOnlyList<string> Teams { get; }

        /// <summary>Название команды для фильтра.</summary>
        string FilterTeam { get; set; }

        /// <summary>Среднее количество очков для отображения.</summary>
        string AveragePoints { get; }

        /// <summary>Сообщение о результате последней операции.</summary>
        string Status { get; }

        /// <summary>Показывает всех гонщиков.</summary>
        ICommand LoadCommand { get; }

        /// <summary>Показывает гонщиков выбранной команды.</summary>
        ICommand FilterCommand { get; }

        /// <summary>Рассчитывает среднее количество очков.</summary>
        ICommand AverageCommand { get; }

        /// <summary>Создаёт пустой черновик.</summary>
        ICommand NewCommand { get; }

        /// <summary>Открывает выбранного гонщика для изменения.</summary>
        ICommand EditCommand { get; }

        /// <summary>Удаляет выбранного гонщика.</summary>
        ICommand DeleteCommand { get; }

        /// <summary>Сохраняет черновик.</summary>
        ICommand SaveCommand { get; }

        /// <summary>Закрывает черновик без сохранения.</summary>
        ICommand CancelCommand { get; }
    }
}
